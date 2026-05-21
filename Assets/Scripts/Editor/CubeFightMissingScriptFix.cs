#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CubeFight.Editor
{
  public static class CubeFightMissingScriptFix
  {
    [MenuItem("CubeFight/Corrigir scripts ausentes (Missing)")]
    public static void FixAll()
    {
      int removed = 0;
      removed += FixPrefab("Assets/Prefabs/PlayerCube.prefab");
      removed += FixPrefab("Assets/Prefabs/EnemyCube.prefab");
      removed += FixScene("Assets/Scenes/GameArena.unity");
      removed += FixScene("Assets/Scenes/MainMenu.unity");

      AssetDatabase.SaveAssets();
      Debug.Log("[CubeFight] Scripts ausentes removidos: " + removed);
    }

    static int FixPrefab(string path)
    {
      GameObject root = PrefabUtility.LoadPrefabContents(path);
      if (root == null)
        return 0;

      int count = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(root);
      PrefabUtility.SaveAsPrefabAsset(root, path);
      PrefabUtility.UnloadPrefabContents(root);
      return count;
    }

    static int FixScene(string path)
    {
      var scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path);
      int count = 0;

      foreach (GameObject go in scene.GetRootGameObjects())
        count += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);

      UnityEditor.SceneManagement.EditorSceneManager.SaveScene(scene);
      return count;
    }
  }
}
#endif
