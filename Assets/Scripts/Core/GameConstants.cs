using UnityEngine;

namespace CubeFight.Core
{
  public static class GameConstants
  {
    public const int MaxHealth = 100;
    public const int AiMaxHealth = 100;

    public const float MoveSpeed = 6f;
    public const float AiMoveSpeed = 3.6f;

    public const float GravityScale = 2.5f;
    public const float JumpForce = 10.5f;

    /// <summary>Altura maxima de um pulo (pes aos pes), alinhada com a fisica do Rigidbody2D.</summary>
    public static float MaxJumpHeight =>
      (JumpForce * JumpForce) / (2f * Mathf.Abs(Physics2D.gravity.y) * GravityScale);

    /// <summary>Distancia vertical entre andares de plataforma (menor = mais facil de subir).</summary>
    public static float PlatformJumpStep => MaxJumpHeight * 0.72f;

    public const float PlayerShootCooldown = 0.55f;
    public const float AiShootCooldown = 0.95f;

    public const float AttackCooldown = PlayerShootCooldown;
    public const float AttackRange = 1f;

    public const float ProjectileSpeed = 12f;
    public const float ProjectileLifetime = 2.5f;
    public const int AttackDamage = 10;

    /// <summary>Vida restaurada ao coletar um cubo verde (metade do tamanho do jogador).</summary>
    public const int HealPickupAmount = 20;

    /// <summary>Escala do cubo coletavel em relacao ao jogador (1 = mesmo tamanho).</summary>
    public const float HealPickupScale = 0.5f;

    public const float HealSpawnInterval = 10f;
    public const int MaxHealPickupsAlive = 1;

    public const float CountdownSeconds = 4f;
    public const int ScorePerKill = 100;
    public const int ScorePerWave = 50;
    public const int ScoreVictoryBonus = 500;

    public const string PrefsP1Color = "CubeFight_P1Color";
    public const string PrefsP2Color = "CubeFight_P2Color";
    public const string PrefsHighScore = "CubeFight_HighScore";
  }
}
