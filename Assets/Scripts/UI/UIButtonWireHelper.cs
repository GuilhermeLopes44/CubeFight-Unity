using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CubeFight.UI
{
  public static class UIButtonWireHelper
  {
    public static void Wire(Transform root, string buttonName, UnityAction action)
    {
      if (!TryWire(root, buttonName, action))
        Debug.LogWarning("[CubeFight] Botao nao encontrado: " + buttonName);
    }

    public static bool TryWire(Transform root, string buttonName, UnityAction action)
    {
      if (root == null || action == null || string.IsNullOrEmpty(buttonName))
        return false;

      foreach (Button button in root.GetComponentsInChildren<Button>(true))
      {
        if (button.gameObject.name != buttonName)
          continue;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
        return true;
      }

      return false;
    }

    public static void WireAllMenuButtons(Transform root, UnityAction onMenu, UnityAction onRestart)
    {
      if (root == null)
        return;

      foreach (Button button in root.GetComponentsInChildren<Button>(true))
      {
        string name = button.gameObject.name;
        UnityAction action = null;

        if (name.StartsWith("BtnMenu"))
          action = onMenu;
        else if (name.StartsWith("BtnRestart"))
          action = onRestart;

        if (action == null)
          continue;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(action);
      }
    }
  }
}
