using CubeFight.Audio;
using CubeFight.Combat;
using CubeFight.Core;
using CubeFight.Managers;
using CubeFight.Utilities;
using UnityEngine;

namespace CubeFight.Enemies
{
  [RequireComponent(typeof(EnemyHealth))]
  [RequireComponent(typeof(Rigidbody2D))]
  public class EnemyController : MonoBehaviour
  {
    [SerializeField] float moveSpeed = 3.5f;
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.18f;
    [SerializeField] LayerMask groundLayers = ~0;

    static readonly Collider2D[] GroundHits = new Collider2D[8];

    EnemyHealth health;
    Rigidbody2D rb;
    Collider2D bodyCollider;
    CubeSfx sfx;
    Transform target;

    float moveX;
    float shootCooldown;
    bool jumpRequested;
    bool grounded;
    float jumpCooldown;
    int facing = 1;

    public bool IsAlive => health != null && health.IsAlive;
    public bool IsGrounded => grounded;
    public int FacingSign => facing;

    void Awake()
    {
      health = GetComponent<EnemyHealth>();
      rb = GetComponent<Rigidbody2D>();
      bodyCollider = GetComponent<Collider2D>();
      sfx = GetComponent<CubeSfx>();
      if (sfx == null)
        sfx = gameObject.AddComponent<CubeSfx>();

      rb.gravityScale = GameConstants.GravityScale;
      rb.constraints = RigidbodyConstraints2D.FreezeRotation;
      rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

      if (groundCheck == null)
      {
        Transform child = transform.Find("GroundCheck");
        if (child != null)
          groundCheck = child;
      }

      health.OnDied += _ => Destroy(gameObject);
    }

    void FixedUpdate()
    {
      if (!MatchManager.CanPlay || !IsAlive)
      {
        rb.velocity = new Vector2(0f, rb.velocity.y);
        return;
      }

      UpdateGrounded();

      if (jumpCooldown > 0f)
        jumpCooldown -= Time.fixedDeltaTime;

      if (jumpRequested && grounded && jumpCooldown <= 0f)
      {
        rb.velocity = new Vector2(rb.velocity.x, GameConstants.JumpForce);
        jumpRequested = false;
        jumpCooldown = 0.25f;
        sfx?.PlayJump();
      }

      float finalMove = moveX;
      if (finalMove == 0f && GetComponent<EnemyAI>() == null && target != null)
      {
        float deltaX = target.position.x - transform.position.x;
        if (Mathf.Abs(deltaX) > 0.5f)
          finalMove = Mathf.Sign(deltaX);
      }

      rb.velocity = new Vector2(finalMove * moveSpeed, rb.velocity.y);
      if (finalMove > 0.05f)
        facing = 1;
      else if (finalMove < -0.05f)
        facing = -1;
    }

    void Update()
    {
      if (shootCooldown > 0f)
        shootCooldown -= Time.deltaTime;
    }

    public void SetMove(float direction)
    {
      moveX = Mathf.Clamp(direction, -1f, 1f);
    }

    public void RequestJump()
    {
      jumpRequested = true;
    }

    public bool TryShoot()
    {
      if (shootCooldown > 0f || target == null)
        return false;

      shootCooldown = GameConstants.AiShootCooldown;
      Vector3 spawnPos = transform.position + new Vector3(0.65f * facing, 0.12f, 0f);
      ProjectileFactory.Spawn(spawnPos, new Vector2(facing, 0f), gameObject);
      sfx?.PlayShoot();
      return true;
    }

    public void SetTarget(Transform player)
    {
      target = player;
    }

    public float GetFeetY()
    {
      if (groundCheck != null)
        return groundCheck.position.y;

      return transform.position.y - 0.55f;
    }

    void UpdateGrounded()
    {
      ContactFilter2D filter = new ContactFilter2D
      {
        useLayerMask = true,
        layerMask = groundLayers,
        useTriggers = false
      };

      int count = Physics2D.OverlapCircle(
        GetGroundCheckPosition(),
        groundCheckRadius,
        filter,
        GroundHits
      );

      grounded = false;
      for (int i = 0; i < count; i++)
      {
        Collider2D col = GroundHits[i];
        if (col == null || col == bodyCollider)
          continue;

        if (col.transform.IsChildOf(transform))
          continue;

        float feetY = GetGroundCheckPosition().y;

        if (FighterGroundHelper.IsStandableFighter(col, transform, feetY))
        {
          grounded = true;
          return;
        }

        if (!IsStandableSurface(col, feetY))
          continue;

        grounded = true;
        return;
      }
    }

    Vector2 GetGroundCheckPosition()
    {
      if (groundCheck != null)
        return groundCheck.position;

      return (Vector2)transform.position + Vector2.down * 0.55f;
    }

    static bool IsStandableSurface(Collider2D col, float feetY)
    {
      bool isPlatform =
        col.CompareTag("Platform") ||
        col.gameObject.name.StartsWith("Platform");

      if (isPlatform)
        return feetY >= col.bounds.max.y - 0.2f;

      if (col.CompareTag("Ground"))
        return true;

      string name = col.gameObject.name;
      return name == "Ground";
    }
  }
}
