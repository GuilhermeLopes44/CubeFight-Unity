using System;
using CubeFight.Core;
using UnityEngine;

namespace CubeFight.Managers
{
  public class ScoreManager : MonoBehaviour
  {
    public static ScoreManager Instance { get; private set; }

    public event Action<int> OnScoreChanged;

    int score;

    public int Score => score;

    void Awake()
    {
      Instance = this;
    }

    public void ResetScore()
    {
      score = 0;
      OnScoreChanged?.Invoke(score);
    }

    public void AddScore(int points)
    {
      score += points;
      OnScoreChanged?.Invoke(score);
    }

    public void AddKillScore()
    {
      AddScore(GameConstants.ScorePerKill);
    }

    public void AddWaveBonus()
    {
      AddScore(GameConstants.ScorePerWave);
    }

    public void SaveHighScoreIfNeeded()
    {
      GameSession.TrySaveHighScore(score);
    }
  }
}
