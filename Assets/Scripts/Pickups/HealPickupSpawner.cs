using System.Collections;
using CubeFight.Core;
using CubeFight.Managers;
using CubeFight.Utilities;
using UnityEngine;

namespace CubeFight.Pickups
{
  [DefaultExecutionOrder(50)]
  public class HealPickupSpawner : MonoBehaviour
  {
    [SerializeField] Vector2 spawnXRange = new Vector2(-7f, 7f);

    int aliveCount;
    bool spawning;

    void OnEnable()
    {
      TrySubscribe();
    }

    void Start()
    {
      TrySubscribe();
      if (MatchManager.CanPlay)
        BeginSpawning();
      else
        StartCoroutine(WaitForMatchStart());
    }

    void OnDisable()
    {
      Unsubscribe();
      StopAllCoroutines();
      spawning = false;
    }

    void TrySubscribe()
    {
      if (MatchManager.Instance == null)
        return;

      MatchManager.Instance.OnMatchStarted -= BeginSpawning;
      MatchManager.Instance.OnMatchStarted += BeginSpawning;
    }

    void Unsubscribe()
    {
      if (MatchManager.Instance == null)
        return;

      MatchManager.Instance.OnMatchStarted -= BeginSpawning;
    }

    IEnumerator WaitForMatchStart()
    {
      while (MatchManager.Instance == null)
        yield return null;

      TrySubscribe();

      while (!MatchManager.CanPlay)
        yield return null;

      BeginSpawning();
    }

    public void BeginSpawning()
    {
      if (spawning)
        return;

      spawning = true;
      StopAllCoroutines();
      StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
      while (MatchManager.CanPlay)
      {
        yield return new WaitForSeconds(GameConstants.HealSpawnInterval);

        if (!MatchManager.CanPlay)
          break;

        if (aliveCount < GameConstants.MaxHealPickupsAlive)
          SpawnPickup();
      }

      spawning = false;
    }

    void SpawnPickup()
    {
      Vector2 position = PickRandomPosition();
      HealPickup pickup = HealPickup.Spawn(position);
      if (pickup == null)
        return;

      aliveCount++;

      PickupTracker tracker = pickup.gameObject.AddComponent<PickupTracker>();
      tracker.OnDestroyed += () => aliveCount = Mathf.Max(0, aliveCount - 1);
    }

    Vector2 PickRandomPosition()
    {
      if (PlatformRegistry.All.Count > 0 && Random.value < 0.55f)
      {
        PlatformData platform = PlatformRegistry.All[Random.Range(0, PlatformRegistry.All.Count)];
        float x = Random.Range(platform.LeftX + 0.4f, platform.RightX - 0.4f);
        return new Vector2(x, platform.TopY + 0.4f);
      }

      float groundX = Random.Range(spawnXRange.x, spawnXRange.y);
      float groundY = ArenaSetup.GroundY + 1.05f;
      return new Vector2(groundX, groundY);
    }

    sealed class PickupTracker : MonoBehaviour
    {
      public event System.Action OnDestroyed;

      void OnDestroy()
      {
        OnDestroyed?.Invoke();
      }
    }
  }
}
