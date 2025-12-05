using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct EnemySpawnData
{
    public GameObject prefab;

    [Header("Score required before this enemy can spawn")]
    public int minScoreRequired;

    [Range(0f, 100f)]
    public float spawnChance;
}



public class PlatformController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform[] wayPoints;
    [SerializeField] private EnemySpawnData[] enemiesToSpawn;
    [SerializeField] private Transform spawnPos;

    [Header("Configuration")]
    [SerializeField] private bool canSpawnEnemy;
    [SerializeField, Range(0f, 100f)] private float spawnChancePercentage = 50f;


    private bool isStopMoving = false;

    private void OnEnable()
    {
        GameEvents.OnPlayerDeath += StopMoving;
        GameEvents.OnGameOver += StopMoving;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerDeath -= StopMoving;
        GameEvents.OnGameOver -= StopMoving;
    }

    private void Start()
    {
        if (canSpawnEnemy)
        {
            SpawnEnemy();
        }
        isStopMoving = false;
    }

    private void Update()
    {
        if (!isStopMoving && GameManager.Instance.hasStarted)
        {
            transform.position += Vector3.up * GameManager.Instance.currentPlatformSpeed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.zero;
        }
    }

    private void SpawnEnemy()
    {
        float roll = Random.Range(0f, 100f);
        if (roll > spawnChancePercentage) return;

        float currentScore = GameManager.Instance.currentScore;

        List<EnemySpawnData> validEnemies = new List<EnemySpawnData>();
        foreach (var enemy in enemiesToSpawn)
        {
            if (currentScore >= enemy.minScoreRequired)
                validEnemies.Add(enemy);
        }

        if (validEnemies.Count == 0) return;

        float totalChance = 0f;
        foreach (var e in validEnemies)
            totalChance += e.spawnChance;

        float rollWeighted = Random.Range(0f, totalChance);
        float cumulative = 0f;

        GameObject enemyPrefab = null;

        foreach (var e in validEnemies)
        {
            cumulative += e.spawnChance;
            if (rollWeighted <= cumulative)
            {
                enemyPrefab = e.prefab;
                break;
            }
        }

        if (enemyPrefab == null) return;

        GameObject enemySpawned = Instantiate(enemyPrefab, spawnPos.position, spawnPos.rotation);
        enemySpawned.transform.parent = this.transform;
        EnemyController enemyController = enemySpawned.GetComponent<EnemyController>();
        if (enemyController != null && wayPoints.Length > 0)
        {
            Transform[] copiedWaypoints = new Transform[wayPoints.Length];
            for (int i = 0; i < wayPoints.Length; i++)
                copiedWaypoints[i] = wayPoints[i];

            enemyController.SetWayPoints(copiedWaypoints);
        }
    }



    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            AudioManager.Instance.PlaySFX("Fireball_Explode");
            Destroy(other.gameObject);
        }
    }

    private void StopMoving()
    {
        isStopMoving = true;
    }
}
