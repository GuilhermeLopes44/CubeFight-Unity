using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Player
{
  [RequireComponent(typeof(SpriteRenderer))]
  public class PlayerVisual : MonoBehaviour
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
      spriteRenderer.color = color;
    }
  }
}
