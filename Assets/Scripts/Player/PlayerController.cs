using CubeFight.Audio;
using CubeFight.Core;
using CubeFight.Managers;
using CubeFight.Utilities;
using UnityEngine;

namespace CubeFight.Player
{
  [RequireComponent(typeof(PlayerHealth))]
  [RequireComponent(typeof(PlayerShooter))]
  public class PlayerController : MonoBehaviour
  {
    [SerializeField] PlayerSlot slot = PlayerSlot.Player1;
    [SerializeField] bool useAiInput;
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.18f;
    [SerializeField] LayerMask groundLayers = ~0;

    static readonly Collider2D[] GroundHits = new Collider2D[8];

    PlayerHealth health;
    PlayerShooter shooter;
    Rigidbody2D rb;
    Collider2D bodyCollider;
    CubeSfx sfx;

    float moveX;
    bool jumpRequested;
    bool shootPressed;
    bool grounded;
    float jumpCooldown;

    public PlayerSlot Slot => slot;
    public PlayerHealth Health => health;
    public bool UseAiInput => useAiInput;
    public bool IsGrounded => grounded;

    void Awake()
    {
      health = GetComponent<PlayerHealth>();
      shooter = GetComponent<PlayerShooter>();
      rb = GetComponent<Rigidbody2D>();
      bodyCollider = GetComponent<Collider2D>();

      rb.gravityScale = GameConstants.GravityScale;
      rb.constraints = RigidbodyConstraints2D.FreezeRotation;
      rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

      sfx = GetComponent<CubeSfx>();
      if (sfx == null)
        sfx = gameObject.AddComponent<CubeSfx>();
    }

    void Update()
    {
      if (!CanAct())
      {
        moveX = 0f;
        return;
      }

      if (useAiInput)
        return;

      ReadHumanInput();
      shooter.SetFacing(moveX);

      if (shootPressed)
        shooter.TryShoot();
    }

    void FixedUpdate()
    {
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

      if (!CanAct())
      {
        rb.velocity = new Vector2(0f, rb.velocity.y);
        return;
      }

      float speed = useAiInput ? GameConstants.AiMoveSpeed : GameConstants.MoveSpeed;
      rb.velocity = new Vector2(moveX * speed, rb.velocity.y);
    }

    bool CanAct()
    {
      if (health == null || !health.IsAlive)
        return false;

      if (MatchManager.Instance == null)
        return true;

      return MatchManager.CanPlay;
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
        if (col == null)
          continue;

        if (col == bodyCollider)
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

    void ReadHumanInput()
    {
      moveX = 0f;
      shootPressed = false;

      if (slot == PlayerSlot.Player1)
      {
        if (Input.GetKey(KeyCode.A)) moveX -= 1f;
        if (Input.GetKey(KeyCode.D)) moveX += 1f;

        if (Input.GetKeyDown(KeyCode.W))
          RequestJump();

        shootPressed =
          Input.GetKeyDown(KeyCode.Space) ||
          Input.GetButtonDown("Fire1");
      }
      else
      {
        if (Input.GetKey(KeyCode.LeftArrow)) moveX -= 1f;
        if (Input.GetKey(KeyCode.RightArrow)) moveX += 1f;

        if (Input.GetKeyDown(KeyCode.UpArrow))
          RequestJump();

        shootPressed =
          Input.GetKeyDown(KeyCode.Return) ||
          Input.GetKeyDown(KeyCode.KeypadEnter);
      }
    }

    public void RequestJump()
    {
      jumpRequested = true;
    }

    public void SetAiMove(Vector2 direction)
    {
      moveX = Mathf.Clamp(direction.x, -1f, 1f);
    }

    public void AiAttack()
    {
      shooter.TryShoot();
    }

    public void FaceDirection(float directionX)
    {
      shooter.SetFacing(directionX);
    }

    public void Configure(PlayerSlot playerSlot, bool aiControlled)
    {
      slot = playerSlot;
      useAiInput = aiControlled;
    }

    public void BindReferences(Transform groundCheckTransform)
    {
      if (groundCheckTransform != null)
        groundCheck = groundCheckTransform;
    }

    public float GetFeetY()
    {
      return GetGroundCheckPosition().y;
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
