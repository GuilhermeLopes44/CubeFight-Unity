using System;
using CubeFight.Audio;
using CubeFight.Combat;
using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Player
{
  public class PlayerHealth : MonoBehaviour, IDamageable
  {
    public event Action<PlayerHealth> OnDied;
    public event Action<int, int> OnHealthChanged;

    [SerializeField] int maxHealth = GameConstants.MaxHealth;

    int currentHealth;
    bool isAlive = true;

    public bool IsAlive => isAlive;
    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    void Awake()
    {
      currentHealth = maxHealth;
    }

    public void ConfigureMaxHealth(int value)
    {
      maxHealth = Mathf.Max(1, value);
    }

    public void ResetHealth()
    {
      isAlive = true;
      currentHealth = maxHealth;
      OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount, GameObject source)
    {
      if (!isAlive) return;

      currentHealth = Mathf.Max(0, currentHealth - amount);
      OnHealthChanged?.Invoke(currentHealth, maxHealth);

      if (currentHealth <= 0)
        Die();
    }

    public void Heal(int amount)
    {
      if (!isAlive || amount <= 0)
        return;

      currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
      OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    void Die()
    {
      isAlive = false;

      CubeSfx sfx = GetComponent<CubeSfx>();
      sfx?.PlayDeath();

      SpriteRenderer sprite = GetComponent<SpriteRenderer>();
      if (sprite != null)
        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, 0.25f);

      Collider2D col = GetComponent<Collider2D>();
      if (col != null) col.enabled = false;

      Rigidbody2D rb = GetComponent<Rigidbody2D>();
      if (rb != null)
      {
        rb.velocity = Vector2.zero;
        rb.simulated = false;
      }

      PlayerController controller = GetComponent<PlayerController>();
      if (controller != null) controller.enabled = false;

      OnDied?.Invoke(this);
    }
  }
}
