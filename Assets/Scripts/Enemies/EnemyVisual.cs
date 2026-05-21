using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Enemies
{
  [RequireComponent(typeof(SpriteRenderer))]
  public class EnemyVisual : MonoBehaviour
  {
    SpriteRenderer spriteRenderer;

    void Awake()
    {
      spriteRenderer = GetComponent<SpriteRenderer>();
      if (spriteRenderer.sprite == null)
        spriteRenderer.sprite = SpriteProvider.WhiteSquare;
    }

    public void SetColor(Color color)
    {
      if (spriteRenderer == null)
        spriteRenderer = GetComponent<SpriteRenderer>();
      spriteRenderer.color = color;
    }
  }
}
