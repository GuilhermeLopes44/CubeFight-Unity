using UnityEngine;

namespace CubeFight.Core
{
  public static class SpriteProvider
  {
    static Sprite whiteSquare;

    public static Sprite WhiteSquare
    {
      get
      {
        if (whiteSquare != null) return whiteSquare;

        Sprite loaded = Resources.Load<Sprite>("WhiteSquare");
        if (loaded != null)
        {
          whiteSquare = loaded;
          return whiteSquare;
        }

        whiteSquare = CreateRuntimeSprite();
        return whiteSquare;
      }
    }

    static Sprite CreateRuntimeSprite()
    {
      Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
      Color[] pixels = new Color[32 * 32];
      for (int i = 0; i < pixels.Length; i++)
        pixels[i] = Color.white;
      tex.SetPixels(pixels);
      tex.Apply();
      tex.filterMode = FilterMode.Point;
      return Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
    }
  }
}
