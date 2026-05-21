using CubeFight.Core;
using CubeFight.Managers;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CubeFight.UI
{
  public class ResultScreenUI : MonoBehaviour
  {
    [SerializeField] GameObject victoryPanel;
    [SerializeField] GameObject defeatPanel;
    [SerializeField] Text titleText;
    [SerializeField] Text scoreText;
    [SerializeField] Text extraText;
    [SerializeField] Text defeatTitleText;
    [SerializeField] Text defeatScoreText;
    [SerializeField] Text defeatExtraText;

    public bool IsScreenVisible { get; private set; }

    void Start()
    {
      HideAll();
    }

    void Update()
    {
      if (!IsScreenVisible)
        return;

      if (Input.GetKeyDown(KeyCode.M) || Input.GetKeyDown(KeyCode.Escape))
        GoToMainMenu();
    }

    public void ShowVictory(bool _, string message, int score)
    {
      PrepareScreen();
      if (victoryPanel != null)
        victoryPanel.SetActive(true);

      WirePanelButtons(victoryPanel);
      SetTexts(message, score, "");
    }

    public void ShowDefeat(string message, int score, int highScore)
    {
      PrepareScreen();
      if (defeatPanel != null)
        defeatPanel.SetActive(true);

      WirePanelButtons(defeatPanel);
      SetDefeatTexts(message, score, "Recorde: " + highScore);
    }

    void PrepareScreen()
    {
      IsScreenVisible = true;
      Time.timeScale = 1f;

      PauseManager pause = FindObjectOfType<PauseManager>();
      if (pause != null)
        pause.ForceResume();

      HideAll();
    }

    void WirePanelButtons(GameObject panel)
    {
      UIButtonWireHelper.WireAllMenuButtons(
        panel != null ? panel.transform : null,
        OnMenuClicked,
        OnRestartClicked
      );
    }

    void SetDefeatTexts(string title, int score, string extra)
    {
      if (defeatTitleText != null) defeatTitleText.text = title;
      else if (titleText != null) titleText.text = title;
      if (defeatScoreText != null) defeatScoreText.text = "Score: " + score;
      else if (scoreText != null) scoreText.text = "Score: " + score;
      if (defeatExtraText != null) defeatExtraText.text = extra;
      else if (extraText != null) extraText.text = extra;
    }

    void SetTexts(string title, int score, string extra)
    {
      if (titleText != null) titleText.text = title;
      if (scoreText != null) scoreText.text = "Score: " + score;
      if (extraText != null) extraText.text = extra;
    }

    public void OnRestartClicked() => LoadScene(SceneNames.GameArena);

    public void OnMenuClicked() => GoToMainMenu();

    void GoToMainMenu() => LoadScene(SceneNames.MainMenu);

    void LoadScene(string sceneName)
    {
      IsScreenVisible = false;
      Time.timeScale = 1f;
      SceneManager.LoadScene(sceneName);
    }

    void HideAll()
    {
      if (victoryPanel != null) victoryPanel.SetActive(false);
      if (defeatPanel != null) defeatPanel.SetActive(false);
    }
  }
}
