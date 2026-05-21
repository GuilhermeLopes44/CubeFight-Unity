using System;
using System.Collections;
using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Managers
{
  [DefaultExecutionOrder(-200)]
  public class MatchManager : MonoBehaviour
  {
    public static MatchManager Instance { get; private set; }
    public static bool CanPlay { get; private set; }

    public event Action OnCountdownStarted;
    public event Action<float> OnCountdownTick;
    public event Action OnMatchStarted;

    [SerializeField] bool autoStartCountdown = true;

    bool matchRunning;

    void Awake()
    {
      Instance = this;
      CanPlay = false;
    }

    void Start()
    {
      if (autoStartCountdown)
        StartCountdown();
    }

    public void StartCountdown()
    {
      if (matchRunning) return;
      StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
      CanPlay = false;
      matchRunning = true;
      OnCountdownStarted?.Invoke();

      float timeLeft = GameConstants.CountdownSeconds;
      while (timeLeft > 0f)
      {
        OnCountdownTick?.Invoke(timeLeft);
        yield return null;
        timeLeft -= Time.deltaTime;
      }

      OnCountdownTick?.Invoke(0f);
      CanPlay = true;
      OnMatchStarted?.Invoke();
    }

    public void StopMatch()
    {
      CanPlay = false;
    }
  }
}
