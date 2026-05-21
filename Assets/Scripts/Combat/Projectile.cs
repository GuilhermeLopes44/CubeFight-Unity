using CubeFight.Core;
using CubeFight.Enemies;
using CubeFight.Player;
using UnityEngine;

namespace CubeFight.Combat
{
  [RequireComponent(typeof(Collider2D))]
  public class Projectile : MonoBehaviour
  {
    Vector2 direction;
    GameObject owner;
    float life;

    public Vector2 Direction => direction;
    public GameObject Owner => owner;

    public bool IsThreatTo(GameObject target)
    {
      if (target == null || owner == null)
        return false;

      if (owner == target || target.transform.IsChildOf(owner.transform))
        return false;

      bool ownerIsPlayer = owner.GetComponent<PlayerController>() != null;
      bool targetIsPlayer = target.GetComponent<PlayerController>() != null;
      bool ownerIsEnemy = owner.GetComponent<EnemyHealth>() != null;
      bool targetIsEnemy = target.GetComponent<EnemyHealth>() != null;

      return (ownerIsPlayer && targetIsEnemy) || (ownerIsEnemy && targetIsPlayer);
    }

    public void Launch(Vector2 dir, GameObject source)
    {
      owner = source;
      direction = dir.sqrMagnitude > 0.01f ? dir.normalized : Vector2.right;
      life = GameConstants.ProjectileLifetime;
      IgnoreOwnerCollision();
    }

    void IgnoreOwnerCollision()
    {
      if (owner == null)
        return;

      Collider2D projectileCollider = GetComponent<Collider2D>();
      Collider2D ownerCollider = owner.GetComponent<Collider2D>();
      if (projectileCollider != null && ownerCollider != null)
        Physics2D.IgnoreCollision(projectileCollider, ownerCollider, true);
    }

    void Update()
    {
      transform.position += (Vector3)(direction * GameConstants.ProjectileSpeed * Time.deltaTime);
      life -= Time.deltaTime;
      if (life <= 0f)
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
      if (other == null)
        return;

      if (owner != null)
      {
        if (other.gameObject == owner)
          return;

        if (other.transform.IsChildOf(owner.transform))
          return;
      }

      IDamageable damageable = other.GetComponent<IDamageable>();
      if (damageable != null && damageable.IsAlive)
      {
        damageable.TakeDamage(GameConstants.AttackDamage, owner);
        Destroy(gameObject);
        return;
      }

      if (HitsEnvironment(other))
        Destroy(gameObject);
    }

    static bool HitsEnvironment(Collider2D other)
    {
      string objectName = other.gameObject.name;
      if (objectName == "Ground" || objectName.StartsWith("Wall") || objectName.StartsWith("Platform"))
        return true;

      return other.CompareTag("Ground") || other.CompareTag("Wall") || other.CompareTag("Platform");
    }
  }
}
