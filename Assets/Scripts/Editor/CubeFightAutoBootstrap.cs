#if UNITY_EDITOR
using UnityEditor;

namespace CubeFight.Editor
{
  [InitializeOnLoad]
  static class CubeFightAutoBootstrap
  {
    const string PrefKey = "CubeFight_SetupCompleted_v3";

    static CubeFightAutoBootstrap()
    {
      EditorApplication.delayCall += TryRunOnce;
    }

    static void TryRunOnce()
    {
      if (EditorApplication.isPlayingOrWillChangePlaymode) return;
      if (EditorPrefs.GetBool(PrefKey, false)) return;

      CubeFightProjectWizard.RunFullSetup();
      EditorPrefs.SetBool(PrefKey, true);
    }

    [MenuItem("CubeFight/Resetar e configurar tudo de novo")]
    static void ResetAndRun()
    {
      EditorPrefs.DeleteKey(PrefKey);
      CubeFightProjectWizard.RunFullSetup();
      EditorPrefs.SetBool(PrefKey, true);
    }
  }
}
#endif
