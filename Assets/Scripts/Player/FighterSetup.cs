using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Player
{
  /// <summary>
  /// Garante que o cubo tenha os componentes certos (vida, tiro, pontos de pulo/disparo).
  /// </summary>
  [DefaultExecutionOrder(-50)]
  public class FighterSetup : MonoBehaviour
  {
    void Awake()
    {
      foreach (PlayerAttack attack in GetComponents<PlayerAttack>())
        Destroy(attack);

      PlayerHealth[] healths = GetComponents<PlayerHealth>();
      for (int i = 1; i < healths.Length; i++)
        Destroy(healths[i]);

      if (GetComponent<PlayerHealth>() == null)
        gameObject.AddComponent<PlayerHealth>();

      if (GetComponent<PlayerController>() == null)
        gameObject.AddComponent<PlayerController>();

      if (GetComponent<PlayerShooter>() == null)
        gameObject.AddComponent<PlayerShooter>();

      if (GetComponent<PlayerVisual>() == null)
        gameObject.AddComponent<PlayerVisual>();

      if (GetComponent<PlayerIdentity>() == null)
        gameObject.AddComponent<PlayerIdentity>();

      Transform groundCheck = GetOrCreateChild("GroundCheck", new Vector3(0f, -0.55f, 0f));
      Transform firePoint = GetOrCreateChild("FirePoint", new Vector3(0.55f, 0.1f, 0f));

      Transform attackPoint = transform.Find("AttackPoint");
      if (attackPoint != null)
        Destroy(attackPoint.gameObject);

      PlayerController controller = GetComponent<PlayerController>();
      controller.BindReferences(groundCheck);

      PlayerShooter shooter = GetComponent<PlayerShooter>();
      shooter.BindReferences(firePoint);

      Rigidbody2D rb = GetComponent<Rigidbody2D>();
      if (rb != null)
      {
        rb.gravityScale = GameConstants.GravityScale;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
      }

      SpriteRenderer sr = GetComponent<SpriteRenderer>();
      if (sr != null && sr.sprite == null)
        sr.sprite = SpriteProvider.WhiteSquare;
    }

    Transform GetOrCreateChild(string childName, Vector3 localPos)
    {
      Transform child = transform.Find(childName);
      if (child != null)
        return child;

      GameObject go = new GameObject(childName);
      go.transform.SetParent(transform);
      go.transform.localPosition = localPos;
      go.transform.localRotation = Quaternion.identity;
      go.transform.localScale = Vector3.one;
      return go.transform;
    }
  }
}
