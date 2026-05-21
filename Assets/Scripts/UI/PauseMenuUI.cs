using CubeFight.Core;
using CubeFight.Managers;
using UnityEngine;

namespace CubeFight.UI
{
  public class PauseMenuUI : MonoBehaviour
  {
    [SerializeField] GameObject panel;

    void Awake()
    {
      UIButtonWireHelper.Wire(transform, "BtnResume", OnResumeClicked);
      UIButtonWireHelper.Wire(transform, "BtnMenu", OnMainMenuClicked);
    }

    void Start()
    {
      SetVisible(false);
    }

    public void SetVisible(bool visible)
    {
      if (panel != null)
        panel.SetActive(visible);
    }

    public void OnResumeClicked()
    {
      FindObjectOfType<PauseManager>()?.Resume();
    }

    public void OnMainMenuClicked()
    {
      Time.timeScale = 1f;
      if (SceneLoader.Instance != null)
        SceneLoader.Instance.LoadScene(SceneNames.MainMenu);
      else
        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneNames.MainMenu);
    }
  }
}
