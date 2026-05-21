using CubeFight.UI;
using UnityEngine;

namespace CubeFight.Managers
{
  public class PauseManager : MonoBehaviour
  {
    [SerializeField] PauseMenuUI pauseMenu;

    bool isPaused;

    void Update()
    {
      if (!Input.GetKeyDown(KeyCode.Escape))
        return;

      ResultScreenUI resultScreen = FindObjectOfType<ResultScreenUI>();
      if (resultScreen != null && resultScreen.IsScreenVisible)
        return;

      TogglePause();
    }

    public void TogglePause()
    {
      isPaused = !isPaused;
      Time.timeScale = isPaused ? 0f : 1f;
      if (pauseMenu != null)
        pauseMenu.SetVisible(isPaused);
    }

    public void Resume()
    {
      isPaused = false;
      Time.timeScale = 1f;
      if (pauseMenu != null)
        pauseMenu.SetVisible(false);
    }

    public void ForceResume()
    {
      Resume();
    }
  }
}
