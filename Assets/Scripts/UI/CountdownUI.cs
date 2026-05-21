using CubeFight.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace CubeFight.UI
{
  public class CountdownUI : MonoBehaviour
  {
    [SerializeField] Text countdownText;
    [SerializeField] GameObject panel;

    void Start()
    {
      if (panel != null) panel.SetActive(true);
      Subscribe();
    }

    void OnEnable() => Subscribe();

    void OnDisable() => Unsubscribe();

    void Subscribe()
    {
      if (MatchManager.Instance == null) return;
      MatchManager.Instance.OnCountdownTick -= UpdateText;
      MatchManager.Instance.OnCountdownTick += UpdateText;
      MatchManager.Instance.OnMatchStarted -= Hide;
      MatchManager.Instance.OnMatchStarted += Hide;
    }

    void Unsubscribe()
    {
      if (MatchManager.Instance == null) return;
      MatchManager.Instance.OnCountdownTick -= UpdateText;
      MatchManager.Instance.OnMatchStarted -= Hide;
    }

    void UpdateText(float secondsLeft)
    {
      if (countdownText == null) return;

      int display = Mathf.CeilToInt(secondsLeft);
      if (display <= 0)
        countdownText.text = "VALENDO!";
      else
        countdownText.text = display.ToString();
    }

    void Hide()
    {
      if (panel != null) panel.SetActive(false);
    }
  }
}
