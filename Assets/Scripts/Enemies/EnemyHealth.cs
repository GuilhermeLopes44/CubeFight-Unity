using System;
using CubeFight.Audio;
using CubeFight.Combat;
using UnityEngine;

namespace CubeFight.Enemies
{
  public class EnemyHealth : MonoBehaviour, IDamageable
  {
    public event Action<EnemyHealth> OnDied;

    [SerializeField] int maxHealth = 2;

    int currentHealth;
    bool isAlive = true;

    public bool IsAlive => isAlive;

    void Awake()
    {
      currentHealth = maxHealth;
    }

    public void TakeDamage(int amount, GameObject source)
    {
      if (!isAlive) return;

      currentHealth -= amount;
      if (currentHealth <= 0)
        Die();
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

      OnDied?.Invoke(this);
    }
  }
}
