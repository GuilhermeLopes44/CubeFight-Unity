using CubeFight.Core;
using CubeFight.Player;
using UnityEngine;

namespace CubeFight.Pickups
{
  /// <summary>Cubo coletavel (metade do tamanho do jogador) que restaura vida.</summary>
  [RequireComponent(typeof(BoxCollider2D))]
  public class HealPickup : MonoBehaviour
  {
    [SerializeField] int healAmount = GameConstants.HealPickupAmount;
    [SerializeField] float bobAmplitude = 0.12f;
    [SerializeField] float bobSpeed = 2.8f;
    [SerializeField] float spinSpeed = 55f;

    Vector2 anchorPosition;

    void Awake()
    {
      BoxCollider2D col = GetComponent<BoxCollider2D>();
      col.isTrigger = true;
      anchorPosition = transform.position;
    }

    void Update()
    {
      float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
      transform.position = anchorPosition + Vector2.up * bob;
      transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
      PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
      if (health == null || !health.IsAlive)
        return;

      if (health.CurrentHealth >= health.MaxHealth)
        return;

      health.Heal(healAmount);
      Destroy(gameObject);
    }

    public static HealPickup Spawn(Vector2 position)
    {
      GameObject obj = new GameObject("HealCube");
      obj.transform.position = position;
      obj.transform.localScale = Vector3.one * GameConstants.HealPickupScale;

      SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
      sr.sprite = SpriteProvider.WhiteSquare;
      sr.color = new Color(0.15f, 1f, 0.45f, 1f);
      sr.sortingOrder = 5;

      BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
      col.size = Vector2.one;

      return obj.AddComponent<HealPickup>();
    }
  }
}
