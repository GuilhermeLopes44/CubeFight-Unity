#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CubeFight.Editor
{
  public static class CubeFightSpriteFix
  {
    const string SpritePath = "Assets/Resources/WhiteSquare.png";

    [MenuItem("CubeFight/Corrigir Sprites (cubos e chao)")]
    public static void FixAllSprites()
    {
      Sprite sprite = GetOrCreateSpriteAsset();
      FixPrefab("Assets/Prefabs/PlayerCube.prefab", sprite);
      FixPrefab("Assets/Prefabs/EnemyCube.prefab", sprite);
      FixFloorInOpenScene(sprite);
      AssetDatabase.SaveAssets();
      Debug.Log("[CubeFight] Sprites corrigidos em prefabs e chao.");
    }

    public static Sprite GetOrCreateSpriteAsset()
    {
      if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        AssetDatabase.CreateFolder("Assets", "Resources");

      Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
      if (existing != null) return existing;

      Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
      Color[] pixels = new Color[32 * 32];
      for (int i = 0; i < pixels.Length; i++)
        pixels[i] = Color.white;
      tex.SetPixels(pixels);
      tex.Apply();

      byte[] png = tex.EncodeToPNG();
      System.IO.File.WriteAllBytes(SpritePath, png);
      Object.DestroyImmediate(tex);

      AssetDatabase.ImportAsset(SpritePath, ImportAssetOptions.ForceUpdate);
      TextureImporter importer = AssetImporter.GetAtPath(SpritePath) as TextureImporter;
      if (importer != null)
      {
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 32;
        importer.filterMode = FilterMode.Point;
        importer.SaveAndReimport();
      }

      return AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
    }

    static void FixPrefab(string path, Sprite sprite)
    {
      GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
      if (prefab == null) return;

      SpriteRenderer sr = prefab.GetComponent<SpriteRenderer>();
      if (sr != null)
      {
        sr.sprite = sprite;
        EditorUtility.SetDirty(prefab);
      }
    }

    static void FixFloorInOpenScene(Sprite sprite)
    {
      GameObject floor = GameObject.Find("Floor");
      if (floor == null) return;

      SpriteRenderer sr = floor.GetComponent<SpriteRenderer>();
      if (sr == null) return;

      sr.sprite = sprite;
      sr.color = new Color(0.22f, 0.28f, 0.38f, 1f);
      sr.sortingOrder = -10;
      EditorUtility.SetDirty(floor);
    }
  }
}
#endif
