using CubeFight.Audio;
using CubeFight.Combat;
using CubeFight.Core;
using CubeFight.Managers;
using UnityEngine;

namespace CubeFight.Player
{
  public class PlayerShooter : MonoBehaviour
  {
    [SerializeField] Transform firePoint;

    float cooldownTimer;
    int facing = 1;
    PlayerController controller;
    CubeSfx sfx;

    void Awake()
    {
      controller = GetComponent<PlayerController>();
      sfx = GetComponent<CubeSfx>();
    }

    void Update()
    {
      if (cooldownTimer > 0f)
        cooldownTimer -= Time.deltaTime;
    }

    public void SetFacing(float moveX)
    {
      if (moveX > 0.05f)
        facing = 1;
      else if (moveX < -0.05f)
        facing = -1;
    }

    public bool TryShoot()
    {
      if (cooldownTimer > 0f)
        return false;

      if (MatchManager.Instance != null && !MatchManager.CanPlay)
        return false;

      bool isAi = controller != null && controller.UseAiInput;
      cooldownTimer = isAi
        ? GameConstants.AiShootCooldown
        : GameConstants.PlayerShootCooldown;

      float spawnOffset = 0.65f;
      Vector3 spawnPos = firePoint != null
        ? firePoint.position
        : transform.position + new Vector3(spawnOffset * facing, 0.12f, 0f);

      ProjectileFactory.Spawn(spawnPos, new Vector2(facing, 0f), gameObject);
      sfx?.PlayShoot();
      return true;
    }

    public void BindReferences(Transform firePointTransform)
    {
      if (firePointTransform != null)
        firePoint = firePointTransform;
    }
  }
}
