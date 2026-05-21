using CubeFight.AI;
using CubeFight.Combat;
using CubeFight.Core;
using CubeFight.Managers;
using CubeFight.Utilities;
using UnityEngine;

namespace CubeFight.Enemies
{
  [RequireComponent(typeof(EnemyController))]
  public class EnemyAI : MonoBehaviour
  {
    [Header("Combate")]
    [SerializeField] float preferredDistance = 5f;
    [SerializeField] float minSafeDistance = 3f;
    [SerializeField] float maxEngageDistance = 8f;
    [SerializeField] float shootRange = 6.5f;
    [SerializeField] float distanceTolerance = 0.45f;

    [Header("Plataformas")]
    [SerializeField] float platformReachX = 2f;
    [SerializeField] float heightAdvantageMin = 0.35f;
    [SerializeField] float climbMoveSpeed = 1f;

    [Header("Esquiva")]
    [SerializeField] float projectileDetectRadius = 4.5f;
    [SerializeField] float dodgeJumpChance = 0.7f;

    [Header("Comportamento")]
    [SerializeField] float thinkInterval = 0.12f;
    [SerializeField] float retreatSpeedMultiplier = 0.85f;
    [SerializeField] float approachSpeedMultiplier = 0.75f;
    [SerializeField] float jumpCooldown = 0.45f;

    static readonly Collider2D[] ThreatHits = new Collider2D[16];

    EnemyController controller;
    Transform target;

    float thinkTimer;
    float jumpTimer;
    PlatformData? currentGoal;
    float moveX;
    bool wantShoot;

    void Awake()
    {
      controller = GetComponent<EnemyController>();
    }

    void Update()
    {
      if (!MatchManager.CanPlay || target == null || controller == null || !controller.IsAlive)
        return;

      jumpTimer -= Time.deltaTime;
      thinkTimer -= Time.deltaTime;

      if (thinkTimer <= 0f)
      {
        thinkTimer = thinkInterval;
        Think();
      }

      controller.SetMove(moveX);

      if (wantShoot)
        controller.TryShoot();

      TryExecuteJump();
    }

    void Think()
    {
      Vector2 toTarget = (Vector2)(target.position - transform.position);
      float distX = Mathf.Abs(toTarget.x);
      float dirToTarget = distX > 0.05f ? Mathf.Sign(toTarget.x) : controller.FacingSign;
      float myFeetY = controller.GetFeetY();
      float targetFeetY = target.position.y - 0.55f;
      bool onPlatform = PlatformRegistry.IsOnPlatform(transform.position.x, myFeetY);
      bool targetAbove = targetFeetY > myFeetY + heightAdvantageMin;
      bool targetBelow = targetFeetY < myFeetY - heightAdvantageMin;
      bool underFire = IsProjectileThreatening();

      if (underFire && !onPlatform)
      {
        currentGoal = PlatformClimbHelper.FindNextReachableStep(
          transform.position.x,
          myFeetY,
          myFeetY + GameConstants.MaxJumpHeight
        );
      }
      else
      {
        currentGoal = PlatformClimbHelper.PickClimbTarget(
          transform.position.x,
          myFeetY,
          targetFeetY,
          targetAbove,
          onPlatform
        );
      }

      bool climbing = PlatformClimbHelper.IsClimbing(currentGoal, myFeetY);
      moveX = ChooseMove(distX, dirToTarget, currentGoal, targetAbove, targetBelow, onPlatform, underFire, climbing);
      wantShoot = CanShoot(distX, targetAbove, onPlatform, underFire, climbing);
    }

    void TryExecuteJump()
    {
      if (!controller.IsGrounded || jumpTimer > 0f)
        return;

      float myFeetY = controller.GetFeetY();
      bool underFire = IsProjectileThreatening();
      bool climbing = PlatformClimbHelper.IsClimbing(currentGoal, myFeetY);

      if (underFire && !climbing && Random.value < dodgeJumpChance)
      {
        controller.RequestJump();
        jumpTimer = jumpCooldown;
        return;
      }

      if (currentGoal.HasValue &&
          PlatformClimbHelper.ShouldJumpForPlatform(
            currentGoal.Value,
            transform.position.x,
            myFeetY,
            platformReachX))
      {
        controller.RequestJump();
        jumpTimer = jumpCooldown;
        return;
      }

      Vector2 toTarget = (Vector2)(target.position - transform.position);
      float distX = Mathf.Abs(toTarget.x);
      float targetFeetY = target.position.y - 0.55f;
      bool targetAbove = targetFeetY > myFeetY + heightAdvantageMin;

      if (!climbing && targetAbove && distX <= maxEngageDistance && toTarget.y > 0.75f)
      {
        controller.RequestJump();
        jumpTimer = jumpCooldown;
      }
    }

    float ChooseMove(
      float distX,
      float dirToTarget,
      PlatformData? goalPlatform,
      bool targetAbove,
      bool targetBelow,
      bool onPlatform,
      bool underFire,
      bool climbing)
    {
      if (goalPlatform.HasValue)
      {
        float climbMove = PlatformClimbHelper.MoveTowardPlatform(
          goalPlatform.Value,
          transform.position.x,
          climbMoveSpeed
        );

        if (Mathf.Abs(climbMove) > 0.01f)
          return climbMove;

        if (onPlatform && targetBelow)
          return 0f;
      }

      if (climbing)
        return 0f;

      if (underFire && distX < minSafeDistance + 1f)
        return -dirToTarget * retreatSpeedMultiplier;

      if (distX < minSafeDistance)
        return -dirToTarget * retreatSpeedMultiplier;

      if (distX > maxEngageDistance)
        return dirToTarget * approachSpeedMultiplier;

      float low = preferredDistance - distanceTolerance;
      float high = preferredDistance + distanceTolerance;

      if (distX < low)
        return -dirToTarget * 0.55f;

      if (distX > high)
        return dirToTarget * 0.55f;

      if (targetAbove && !goalPlatform.HasValue)
        return dirToTarget * approachSpeedMultiplier;

      return 0f;
    }

    bool CanShoot(float distX, bool targetAbove, bool onPlatform, bool underFire, bool climbing)
    {
      if (climbing)
        return false;

      if (distX < minSafeDistance - 0.2f || distX > shootRange)
        return false;

      if (underFire && !onPlatform)
        return false;

      if (onPlatform && targetAbove)
        return true;

      return !targetAbove || onPlatform;
    }

    bool IsProjectileThreatening()
    {
      ContactFilter2D filter = new ContactFilter2D
      {
        useTriggers = true,
        useLayerMask = false
      };

      int count = Physics2D.OverlapCircle(
        transform.position,
        projectileDetectRadius,
        filter,
        ThreatHits
      );

      for (int i = 0; i < count; i++)
      {
        Collider2D col = ThreatHits[i];
        if (col == null)
          continue;

        Projectile projectile = col.GetComponent<Projectile>();
        if (projectile == null || !projectile.IsThreatTo(gameObject))
          continue;

        Vector2 toMe = (Vector2)transform.position - (Vector2)col.transform.position;
        float dist = toMe.magnitude;
        if (dist < 0.15f)
          continue;

        if (Vector2.Dot(projectile.Direction, toMe.normalized) > 0.55f && dist < projectileDetectRadius)
          return true;
      }

      return false;
    }

    public void SetTarget(Transform playerTarget)
    {
      target = playerTarget;
    }
  }
}
