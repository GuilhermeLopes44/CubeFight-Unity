using System.Collections;
using CubeFight.Core;
using CubeFight.Enemies;
using CubeFight.Player;
using UnityEngine;

namespace CubeFight.Managers
{
  public class WaveSpawner : MonoBehaviour
  {
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] float delayBetweenWaves = 3f;
    [SerializeField] int baseEnemiesPerWave = 2;

    Transform playerTarget;
    int currentWave;
    bool spawning;

    public int CurrentWave => currentWave;

    public void Initialize(Transform target)
    {
      playerTarget = target;
    }

    public void StartWaves()
    {
      if (!spawning)
        StartCoroutine(WaveLoop());
    }

    IEnumerator WaveLoop()
    {
      spawning = true;
      yield return new WaitForSeconds(delayBetweenWaves);

      while (true)
      {
        if (!MatchManager.CanPlay) yield return null;
        currentWave++;
        ScoreManager.Instance?.AddWaveBonus();
        yield return StartCoroutine(SpawnWave(currentWave));
        yield return new WaitForSeconds(delayBetweenWaves);
      }
    }

    IEnumerator SpawnWave(int wave)
    {
      int count = baseEnemiesPerWave + wave - 1;

      for (int i = 0; i < count; i++)
      {
        SpawnEnemy();
        yield return new WaitForSeconds(0.4f);
      }

      yield return new WaitUntil(() => FindObjectsOfType<EnemyHealth>().Length == 0);
    }

    void SpawnEnemy()
    {
      if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0) return;

      Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
      Vector3 pos = point.position;
      pos.y = -2.95f;
      GameObject enemy = Instantiate(enemyPrefab, pos, Quaternion.identity);

      EnemyController controller = enemy.GetComponent<EnemyController>();
      if (controller != null)
        controller.SetTarget(playerTarget);

      EnemyAI ai = enemy.GetComponent<EnemyAI>();
      if (ai == null)
        ai = enemy.AddComponent<EnemyAI>();
      ai.SetTarget(playerTarget);

      EnemyHealth health = enemy.GetComponent<EnemyHealth>();
      if (health != null)
        health.OnDied += _ => ScoreManager.Instance?.AddKillScore();

      EnemyVisual visual = enemy.GetComponent<EnemyVisual>();
      if (visual != null)
        visual.SetColor(new Color(1f, 0.4f + Random.value * 0.2f, 0.2f));
    }
  }
}
