using System.Collections;
using CubeFight.Core;
using CubeFight.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace CubeFight.UI
{
  public class GameHUD : MonoBehaviour
  {
    [SerializeField] Text scoreText;
    [SerializeField] Text waveText;
    [SerializeField] Text p1HealthText;
    [SerializeField] Text p2HealthText;
    [SerializeField] GameObject p2HealthPanel;

    void Start()
    {
      ApplyLayout();

      if (p2HealthPanel != null)
        p2HealthPanel.SetActive(GameSession.Mode != GameMode.Survival);

      if (waveText != null)
        waveText.gameObject.SetActive(GameSession.Mode == GameMode.Survival);

      if (ScoreManager.Instance != null)
      {
        ScoreManager.Instance.OnScoreChanged += UpdateScore;
        StartCoroutine(ShowControlsHintThenScore());
      }
    }

    void ApplyLayout()
    {
      HudLayout.ApplyTopLeft(
        scoreText != null ? scoreText.rectTransform : null,
        new Vector2(16f, -16f),
        new Vector2(340f, 40f)
      );

      HudLayout.ApplyTopLeft(
        p1HealthText != null ? p1HealthText.rectTransform : null,
        new Vector2(16f, -56f),
        new Vector2(340f, 40f)
      );

      if (p2HealthPanel != null)
      {
        HudLayout.ApplyTopRight(
          p2HealthPanel.GetComponent<RectTransform>(),
          new Vector2(-16f, -16f),
          new Vector2(340f, 40f)
        );
      }

      HudLayout.ApplyTopRight(
        p2HealthText != null ? p2HealthText.rectTransform : null,
        Vector2.zero,
        new Vector2(340f, 40f)
      );

      if (waveText != null)
      {
        HudLayout.ApplyTopRight(
          waveText.rectTransform,
          new Vector2(-16f, -56f),
          new Vector2(220f, 40f)
        );
      }
    }

    IEnumerator ShowControlsHintThenScore()
    {
      if (scoreText != null)
        scoreText.text = GetControlsHint();

      yield return new WaitForSeconds(4f);

      if (ScoreManager.Instance != null)
        UpdateScore(ScoreManager.Instance.Score);
    }

    string GetControlsHint()
    {
      if (GameSession.Mode == GameMode.LocalMultiplayer)
        return "P1: AD mover, W pular, Espaco atirar | P2: Setas, Enter atirar";
      if (GameSession.Mode == GameMode.Singleplayer)
        return "A/D mover | W pular | Espaco atirar | Derrote a IA!";
      return "A/D mover | W pular | Espaco atirar | Esc pause";
    }

    void Update()
    {
      if (GameSession.Mode == GameMode.Survival && waveText != null)
      {
        WaveSpawner spawner = FindObjectOfType<WaveSpawner>();
        if (spawner != null)
          waveText.text = "Onda: " + spawner.CurrentWave;
      }
    }

    public void UpdateHealth(PlayerSlot slot, int current, int max, string label = null)
    {
      string name = label ?? (slot == PlayerSlot.Player1 ? "Você" : "IA");
      string text = name + ": " + current + "/" + max;
      if (slot == PlayerSlot.Player1 && p1HealthText != null)
        p1HealthText.text = text;
      if (slot == PlayerSlot.Player2 && p2HealthText != null)
        p2HealthText.text = text;
    }

    void UpdateScore(int score)
    {
      if (scoreText != null)
        scoreText.text = "Score: " + score;
    }
  }
}
