#if UNITY_EDITOR
using CubeFight.Combat;
using CubeFight.Enemies;
using CubeFight.Player;
using UnityEditor;
using UnityEngine;

namespace CubeFight.Editor
{
  public static class CubeFightGameplayFix
  {
    const string ProjectilePath = "Assets/Resources/ProjectileBall.prefab";

    [MenuItem("CubeFight/Corrigir gameplay (pulo, tiro, chao)")]
    public static void FixGameplay()
    {
      CreateProjectilePrefab();
      FixPlayerPrefab();
      FixEnemyPrefab();
      AssetDatabase.SaveAssets();
      Debug.Log("[CubeFight] Gameplay corrigido: pulo, bolinhas e chao.");
    }

    public static void FixGameplaySilent()
    {
      CreateProjectilePrefab();
      FixPlayerPrefab();
      FixEnemyPrefab();
    }

    static void CreateProjectilePrefab()
    {
      GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(ProjectilePath);
      if (existing != null) return;

      GameObject ball = new GameObject("ProjectileBall");
      SpriteRenderer sr = ball.AddComponent<SpriteRenderer>();
      sr.sprite = CubeFightSpriteFix.GetOrCreateSpriteAsset();
      sr.color = Color.yellow;
      ball.transform.localScale = new Vector3(0.35f, 0.35f, 1f);

      CircleCollider2D col = ball.AddComponent<CircleCollider2D>();
      col.isTrigger = true;
      col.radius = 0.2f;

      Rigidbody2D rb = ball.AddComponent<Rigidbody2D>();
      rb.bodyType = RigidbodyType2D.Kinematic;
      rb.gravityScale = 0f;

      ball.AddComponent<Projectile>();

      if (!AssetDatabase.IsValidFolder("Assets/Resources"))
        AssetDatabase.CreateFolder("Assets", "Resources");

      PrefabUtility.SaveAsPrefabAsset(ball, ProjectilePath);
      Object.DestroyImmediate(ball);
    }

    static void FixPlayerPrefab()
    {
      string path = "Assets/Prefabs/PlayerCube.prefab";
      GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
      if (prefab == null) return;

      GameObject root = PrefabUtility.LoadPrefabContents(path);

      foreach (PlayerAttack attack in root.GetComponents<PlayerAttack>())
        Object.DestroyImmediate(attack, true);

      PlayerHealth[] healths = root.GetComponents<PlayerHealth>();
      for (int i = 1; i < healths.Length; i++)
        Object.DestroyImmediate(healths[i], true);

      if (root.GetComponent<PlayerShooter>() == null)
        root.AddComponent<PlayerShooter>();

      FighterSetup setup = root.GetComponent<FighterSetup>();
      if (setup == null)
        setup = root.AddComponent<FighterSetup>();

      Rigidbody2D rb = root.GetComponent<Rigidbody2D>();
      if (rb != null)
        rb.gravityScale = 2.5f;

      Transform groundCheck = root.transform.Find("GroundCheck");
      if (groundCheck == null)
      {
        GameObject gc = new GameObject("GroundCheck");
        gc.transform.SetParent(root.transform);
        gc.transform.localPosition = new Vector3(0f, -0.55f, 0f);
        groundCheck = gc.transform;
      }

      Transform firePoint = root.transform.Find("FirePoint");
      if (firePoint == null)
      {
        GameObject fp = new GameObject("FirePoint");
        fp.transform.SetParent(root.transform);
        fp.transform.localPosition = new Vector3(0.55f, 0.1f, 0f);
        firePoint = fp.transform;
      }

      PlayerShooter shooter = root.GetComponent<PlayerShooter>();
      SerializedObject so = new SerializedObject(shooter);
      so.FindProperty("firePoint").objectReferenceValue = firePoint;
      so.ApplyModifiedProperties();

      PlayerController controller = root.GetComponent<PlayerController>();
      SerializedObject pc = new SerializedObject(controller);
      pc.FindProperty("groundCheck").objectReferenceValue = groundCheck;
      pc.ApplyModifiedProperties();

      PrefabUtility.SaveAsPrefabAsset(root, path);
      PrefabUtility.UnloadPrefabContents(root);
    }

    static void FixEnemyPrefab()
    {
      string path = "Assets/Prefabs/EnemyCube.prefab";
      GameObject root = PrefabUtility.LoadPrefabContents(path);
      if (root == null) return;

      if (root.GetComponent<EnemyAI>() == null)
        root.AddComponent<EnemyAI>();

      Rigidbody2D rb = root.GetComponent<Rigidbody2D>();
      if (rb != null)
        rb.gravityScale = 2.5f;

      Transform groundCheck = root.transform.Find("GroundCheck");
      if (groundCheck == null)
      {
        GameObject gc = new GameObject("GroundCheck");
        gc.transform.SetParent(root.transform);
        gc.transform.localPosition = new Vector3(0f, -0.55f, 0f);
        groundCheck = gc.transform;
      }

      EnemyController controller = root.GetComponent<EnemyController>();
      if (controller != null)
      {
        SerializedObject so = new SerializedObject(controller);
        so.FindProperty("groundCheck").objectReferenceValue = groundCheck;
        so.ApplyModifiedProperties();
      }

      PrefabUtility.SaveAsPrefabAsset(root, path);
      PrefabUtility.UnloadPrefabContents(root);
    }
  }
}
#endif
