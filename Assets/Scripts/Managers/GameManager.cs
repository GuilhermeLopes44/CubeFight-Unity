using CubeFight.AI;
using CubeFight.Core;
using CubeFight.Pickups;
using CubeFight.Player;
using CubeFight.UI;
using CubeFight.Utilities;
using UnityEngine;

namespace CubeFight.Managers
{
  public class GameManager : MonoBehaviour
  {
    [Header("Prefabs")]
    [SerializeField] private GameObject playerPrefab;

    [Header("Spawn Points")]
    [SerializeField] private Transform player1Spawn;
    [SerializeField] private Transform player2Spawn;

    [Header("References")]
    [SerializeField] private WaveSpawner waveSpawner;
    [SerializeField] private GameHUD hud;
    [SerializeField] private ResultScreenUI resultScreen;

    private PlayerController player1;
    private PlayerController player2;
    private bool matchEnded;

    void Start()
    {
      GameSession.LoadColorsFromPrefs();

      if (ScoreManager.Instance != null)
        ScoreManager.Instance.ResetScore();

      SetupMode();

      if (MatchManager.Instance != null)
        MatchManager.Instance.StartCountdown();
    }

    void SetupMode()
    {
      switch (GameSession.Mode)
      {
        case GameMode.Singleplayer:
          SetupSingleplayer();
          break;
        case GameMode.LocalMultiplayer:
          SetupLocalMultiplayer();
          break;
        case GameMode.Survival:
          SetupSurvival();
          break;
      }
    }

    void SetupSingleplayer()
    {
      EnsureArena();

      player1 = SpawnFighter(
        player1Spawn,
        PlayerSlot.Player1,
        false,
        "Você",
        GameSession.Player1Color,
        new Color(0.2f, 0.75f, 1f)
      );

      player2 = SpawnFighter(
        player2Spawn,
        PlayerSlot.Player2,
        true,
        "IA",
        GameSession.Player2Color,
        new Color(1f, 0.35f, 0.35f)
      );

      OpponentAI ai = player2.GetComponent<OpponentAI>();
      if (ai == null)
        ai = player2.gameObject.AddComponent<OpponentAI>();
      ai.SetTarget(player1.transform);

      RegisterVersusRules();
      RefreshHudHealth();
    }

    void SetupLocalMultiplayer()
    {
      EnsureArena();

      player1 = SpawnFighter(
        player1Spawn,
        PlayerSlot.Player1,
        false,
        "Jogador 1",
        GameSession.Player1Color,
        GameSession.Player1Color
      );

      player2 = SpawnFighter(
        player2Spawn,
        PlayerSlot.Player2,
        false,
        "Jogador 2",
        GameSession.Player2Color,
        GameSession.Player2Color
      );

      RegisterVersusRules();
      RefreshHudHealth();
    }

    void SetupSurvival()
    {
      EnsureArena();

      player1 = SpawnFighter(
        player1Spawn,
        PlayerSlot.Player1,
        false,
        "Você",
        GameSession.Player1Color,
        GameSession.Player1Color
      );

      player1.Health.OnDied += _ => EndSurvival();

      if (waveSpawner != null)
      {
        waveSpawner.Initialize(player1.transform);

        if (MatchManager.Instance != null)
        {
          MatchManager.Instance.OnMatchStarted += () =>
          {
            waveSpawner.StartWaves();
          };
        }
      }

      RefreshHudHealth();
    }

    void EnsureArena()
    {
      if (FindObjectOfType<ArenaSetup>() == null)
      {
        GameObject arenaObj = new GameObject("ArenaSetup");
        arenaObj.AddComponent<ArenaSetup>();
      }

      HealPickupSpawner spawner = FindObjectOfType<HealPickupSpawner>();
      if (spawner == null)
      {
        GameObject spawnerObj = new GameObject("HealPickupSpawner");
        spawner = spawnerObj.AddComponent<HealPickupSpawner>();
      }

      if (MatchManager.Instance != null)
      {
        MatchManager.Instance.OnMatchStarted -= spawner.BeginSpawning;
        MatchManager.Instance.OnMatchStarted += spawner.BeginSpawning;
      }
    }

    void RegisterVersusRules()
    {
      if (player1 != null)
        player1.Health.OnDied += _ => EndVersus(player2);

      if (player2 != null)
        player2.Health.OnDied += _ => EndVersus(player1);
    }

    PlayerController SpawnFighter(
      Transform spawn,
      PlayerSlot slot,
      bool isAI,
      string displayName,
      Color sessionColor,
      Color fallbackColor
    )
    {
      Vector3 position = spawn != null
        ? spawn.position
        : GetDefaultSpawn(slot);

      GameObject obj = Instantiate(playerPrefab, position, Quaternion.identity);

      if (obj.GetComponent<FighterSetup>() == null)
        obj.AddComponent<FighterSetup>();

      PlayerController controller = obj.GetComponent<PlayerController>();
      if (controller != null)
        controller.Configure(slot, isAI);

      PlayerIdentity identity = obj.GetComponent<PlayerIdentity>();
      if (identity != null)
        identity.Configure(slot, !isAI, displayName);

      Color fighterColor = sessionColor.a > 0.01f ? sessionColor : fallbackColor;
      PlayerVisual visual = obj.GetComponent<PlayerVisual>();
      if (visual != null)
        visual.SetColor(fighterColor);

      PlayerHealth health = obj.GetComponent<PlayerHealth>();
      if (health != null)
      {
        health.ConfigureMaxHealth(
          isAI ? GameConstants.AiMaxHealth : GameConstants.MaxHealth
        );
        health.ResetHealth();
        health.OnHealthChanged += (current, max) =>
        {
          if (hud != null)
            hud.UpdateHealth(slot, current, max, displayName);
        };
      }

      return controller;
    }

    Vector3 GetDefaultSpawn(PlayerSlot slot)
    {
      float x = slot == PlayerSlot.Player1 ? -4f : 4f;
      return new Vector3(x, ArenaSetup.GroundY + 1f, 0f);
    }

    void RefreshHudHealth()
    {
      if (hud == null)
        return;

      if (player1 != null && player1.Health != null)
        hud.UpdateHealth(
          PlayerSlot.Player1,
          player1.Health.CurrentHealth,
          player1.Health.MaxHealth,
          "Você"
        );

      if (player2 != null && player2.Health != null)
      {
        string p2Name = GameSession.Mode == GameMode.Singleplayer ? "IA" : "P2";
        hud.UpdateHealth(
          PlayerSlot.Player2,
          player2.Health.CurrentHealth,
          player2.Health.MaxHealth,
          p2Name
        );
      }
    }

    void EndVersus(PlayerController winner)
    {
      if (matchEnded || !MatchManager.CanPlay)
        return;

      matchEnded = true;

      if (MatchManager.Instance != null)
        MatchManager.Instance.StopMatch();

      string winnerName = "Empate";
      if (winner != null)
      {
        PlayerIdentity identity = winner.GetComponent<PlayerIdentity>();
        winnerName = identity != null ? identity.DisplayName : "Vencedor";
      }

      string message = winnerName + " venceu!";
      int currentScore = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;

      if (GameSession.Mode == GameMode.Singleplayer)
      {
        bool playerWon = winner != null && winner.Slot == PlayerSlot.Player1;

        if (playerWon)
        {
          if (ScoreManager.Instance != null)
            ScoreManager.Instance.AddScore(GameConstants.ScoreVictoryBonus);

          if (resultScreen != null)
          {
            resultScreen.ShowVictory(
              true,
              message,
              ScoreManager.Instance != null ? ScoreManager.Instance.Score : currentScore
            );
          }
        }
        else if (resultScreen != null)
        {
          resultScreen.ShowDefeat("Você perdeu!", currentScore, GameSession.GetHighScore());
        }
      }
      else
      {
        if (ScoreManager.Instance != null)
          ScoreManager.Instance.AddScore(GameConstants.ScoreVictoryBonus);

        if (resultScreen != null)
        {
          resultScreen.ShowVictory(
            true,
            message,
            ScoreManager.Instance != null ? ScoreManager.Instance.Score : currentScore
          );
        }
      }
    }

    void EndSurvival()
    {
      if (matchEnded)
        return;

      matchEnded = true;

      if (MatchManager.Instance != null)
        MatchManager.Instance.StopMatch();

      int score = ScoreManager.Instance != null ? ScoreManager.Instance.Score : 0;

      if (ScoreManager.Instance != null)
        ScoreManager.Instance.SaveHighScoreIfNeeded();

      if (resultScreen != null)
      {
        resultScreen.ShowDefeat("Você foi derrotado!", score, GameSession.GetHighScore());
      }
    }
  }
}
