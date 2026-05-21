using UnityEditor;
using UnityEngine;

namespace CubeFight.Editor
{
  public static class CubeFightSceneSetup
  {
    public static void AddScenesToBuild()
    {
      EditorBuildSettings.scenes = new[]
      {
        new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
        new EditorBuildSettingsScene("Assets/Scenes/GameArena.unity", true)
      };
      Debug.Log("Cenas MainMenu e GameArena adicionadas ao Build Settings.");
    }
  }
}
