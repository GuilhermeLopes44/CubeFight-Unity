using UnityEngine;
using UnityEngine.UI;

namespace CubeFight.UI
{
  public static class HudLayout
  {
    public static void ApplyTopLeft(RectTransform rect, Vector2 offset, Vector2 size)
    {
      if (rect == null)
        return;

      rect.anchorMin = new Vector2(0f, 1f);
      rect.anchorMax = new Vector2(0f, 1f);
      rect.pivot = new Vector2(0f, 1f);
      rect.anchoredPosition = offset;
      rect.sizeDelta = size;

      Text text = rect.GetComponent<Text>();
      if (text != null)
        text.alignment = TextAnchor.UpperLeft;
    }

    public static void ApplyTopRight(RectTransform rect, Vector2 offset, Vector2 size)
    {
      if (rect == null)
        return;

      rect.anchorMin = new Vector2(1f, 1f);
      rect.anchorMax = new Vector2(1f, 1f);
      rect.pivot = new Vector2(1f, 1f);
      rect.anchoredPosition = offset;
      rect.sizeDelta = size;

      Text text = rect.GetComponent<Text>();
      if (text != null)
        text.alignment = TextAnchor.UpperRight;
    }
  }
}
