using CubeFight.Core;
using CubeFight.Managers;
using CubeFight.Player;
using CubeFight.Utilities;
using UnityEngine;

namespace CubeFight.AI
{
  [RequireComponent(typeof(PlayerController))]
  public class OpponentAI : MonoBehaviour
  {
    [Header("Distancia de combate")]
    [SerializeField] float preferredDistance = 5.5f;
    [SerializeField] float minSafeDistance = 3.2f;
    [SerializeField] float maxEngageDistance = 8f;
    [SerializeField] float shootRange = 8f;
    [SerializeField] float distanceTolerance = 0.5f;

    [Header("Plataformas")]
    [SerializeField] float platformReachX = 2f;
    [SerializeField] float heightAdvantageMin = 0.35f;
    [SerializeField] float climbMoveSpeed = 1f;

    [Header("Comportamento")]
    [SerializeField] float thinkInterval = 0.12f;
    [SerializeField] float retreatSpeedMultiplier = 0.8f;
    [SerializeField] float approachSpeedMultiplier = 0.7f;
    [SerializeField] float jumpCooldown = 0.45f;

    PlayerController controller;
    PlayerHealth health;
    Transform target;

    float thinkTimer;
    float jumpTimer;
    PlatformData? currentGoal;
    float moveX;
    bool wantShoot;

    void Awake()
    {
      controller = GetComponent<PlayerController>();
      health = GetComponent<PlayerHealth>();
    }

    void Update()
    {
      if (!MatchManager.CanPlay || target == null || health == null || !health.IsAlive)
        return;

      jumpTimer -= Time.deltaTime;
      thinkTimer -= Time.deltaTime;

      if (thinkTimer <= 0f)
      {
        thinkTimer = thinkInterval;
        Think();
      }

      controller.SetAiMove(new Vector2(moveX, 0f));

      if (wantShoot)
        controller.AiAttack();

      TryExecuteJump();
    }

    void Think()
    {
      Vector2 toTarget = (Vector2)(target.position - transform.position);
      float distX = Mathf.Abs(toTarget.x);
      float dirToTarget = distX > 0.05f ? Mathf.Sign(toTarget.x) : 1f;
      float myFeetY = controller.GetFeetY();
      float targetFeetY = target.position.y - 0.55f;
      bool onPlatform = PlatformRegistry.IsOnPlatform(transform.position.x, myFeetY);
      bool targetAbove = targetFeetY > myFeetY + heightAdvantageMin;
      bool targetBelow = targetFeetY < myFeetY - heightAdvantageMin;

      currentGoal = PlatformClimbHelper.PickClimbTarget(
        transform.position.x,
        myFeetY,
        targetFeetY,
        targetAbove,
        onPlatform
      );

      bool climbing = PlatformClimbHelper.IsClimbing(currentGoal, myFeetY);

      moveX = ChooseMove(distX, dirToTarget, currentGoal, targetAbove, targetBelow, onPlatform, climbing);
      controller.FaceDirection(climbing && currentGoal.HasValue
        ? Mathf.Sign(currentGoal.Value.Center.x - transform.position.x)
        : dirToTarget);

      wantShoot = CanShootSafely(distX, targetAbove, onPlatform, climbing);
    }

    void TryExecuteJump()
    {
      if (!controller.IsGrounded || jumpTimer > 0f)
        return;

      float myFeetY = controller.GetFeetY();
      Vector2 toTarget = (Vector2)(target.position - transform.position);
      float distX = Mathf.Abs(toTarget.x);
      float targetFeetY = target.position.y - 0.55f;
      bool targetAbove = targetFeetY > myFeetY + heightAdvantageMin;
      bool climbing = PlatformClimbHelper.IsClimbing(currentGoal, myFeetY);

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

      if (distX < minSafeDistance)
        return -dirToTarget * retreatSpeedMultiplier;

      if (distX > maxEngageDistance)
        return dirToTarget * approachSpeedMultiplier;

      float low = preferredDistance - distanceTolerance;
      float high = preferredDistance + distanceTolerance;

      if (distX < low)
        return -dirToTarget * 0.5f;

      if (distX > high)
        return dirToTarget * 0.5f;

      if (targetAbove && !goalPlatform.HasValue)
        return dirToTarget * approachSpeedMultiplier;

      return 0f;
    }

    bool CanShootSafely(float distX, bool targetAbove, bool onPlatform, bool climbing)
    {
      if (climbing)
        return false;

      if (distX < minSafeDistance || distX > shootRange)
        return false;

      if (onPlatform && targetAbove)
        return true;

      return !targetAbove || onPlatform;
    }

    public void SetTarget(Transform playerTarget)
    {
      target = playerTarget;
    }
  }
}
