using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct SpawnableItem
{
    public GameObject prefab;

    [Range(0f, 100f)]
    public float spawnChance;

    [Header("Score required before this can spawn")]
    public int minScoreRequired;
}

public class PlatformSpawner : MonoBehaviour
{
    [Header("Platform & Enemy Settings")]
    [SerializeField] private SpawnableItem[] platformsToSpawn;
    [SerializeField] private SpawnableItem[] enemiesToSpawn;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject decisionPlatformPrefab;
    [SerializeField] private Transform decisionSpawnPoint;

    [Header("Spawn Configurations")]
    [SerializeField, Range(0f, 100f)] private float doublePlatformChance = 30f;
    [SerializeField, Range(0f, 100f)] private float enemySpawnChance = 20f;
    [SerializeField] private float delayTimer = 1f;
    [SerializeField] private int maxConsecutiveSpawns = 2;

    private bool hasBeenCreated = false;
    private bool isSpawning = false;
    private float spawnTimer = 0f;

    private Dictionary<int, int> consecutiveCounts;
    private int lastSpawnPoint = -1;
    private void OnEnable()
    {
        GameEvents.OnGameStart += StartSpawning;
        GameEvents.OnGameRestart += ContinueSpawning;
        GameEvents.OnDecisionStart += StopSpawning;
        GameEvents.OnDecisionStart += SpawnSpecialPrefab;
        GameEvents.OnContinueAttempt += ContinueSpawning;

    }

    private void OnDisable()
    {
        GameEvents.OnGameStart -= StartSpawning;
        GameEvents.OnGameRestart -= ContinueSpawning;
        GameEvents.OnDecisionStart -= StopSpawning;
        GameEvents.OnDecisionStart -= SpawnSpecialPrefab;
        GameEvents.OnContinueAttempt -= ContinueSpawning;
    }
    private void Start()
    {
        consecutiveCounts = new Dictionary<int, int>();
        for (int i = 0; i < spawnPoints.Length; i++)
            consecutiveCounts[i] = 0;

        if (GameManager.Instance.hasStarted)
        {
            StartSpawning();
        }
    }

    private void Update()
    {
        if (!isSpawning || GameManager.Instance.isAllStatePause || GameManager.Instance.isGameOver)
            return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnPlatformsOrEnemies();
            float dynamicInterval = GameManager.Instance.GetDynamicSpawnInterval();
            spawnTimer = dynamicInterval;
        }
    }

    private void SpawnPlatformsOrEnemies()
    {
        if (GameManager.Instance.currentScore >= GameManager.Instance.currentScoreDecisionThreshold &&
            GameManager.Instance.hasDecision)
        {
            StopSpawning();
            SpawnSpecialPrefab();
            return;
        }

        int spawnCount = 1;
        if (Random.Range(0f, 100f) < doublePlatformChance && spawnPoints.Length > 1)
            spawnCount = 2;

        List<int> usedSpawnIndices = new List<int>();
        int enemiesSpawned = 0;
        int maxEnemiesPerSpawn = 2;

        for (int i = 0; i < spawnCount; i++)
        {
            int randPoint = GetValidSpawnPoint(usedSpawnIndices);
            if (randPoint == -1) continue; // fallback if no valid point

            usedSpawnIndices.Add(randPoint);
            if (lastSpawnPoint >= 0 && lastSpawnPoint != randPoint)
                consecutiveCounts[lastSpawnPoint] = 0;

            consecutiveCounts[randPoint]++;
            lastSpawnPoint = randPoint;

            bool spawnEnemy = enemiesToSpawn.Length > 0 &&
                              enemiesSpawned < maxEnemiesPerSpawn &&
                              Random.Range(0f, 100f) < enemySpawnChance;


            GameObject prefabToSpawn = spawnEnemy ? GetRandomItem(enemiesToSpawn) : GetRandomItem(platformsToSpawn);

           
            if (prefabToSpawn == null)
            {
                prefabToSpawn = GetRandomItem(platformsToSpawn);
                spawnEnemy = false; 
            }

            if (prefabToSpawn != null)
            {
                Instantiate(prefabToSpawn, spawnPoints[randPoint].position, spawnPoints[randPoint].rotation);
                if (spawnEnemy) enemiesSpawned++;
            }
        }
    }

    private GameObject GetRandomItem(SpawnableItem[] items)
    {
        float currentScore = GameManager.Instance.currentScore;

        List<SpawnableItem> validItems = new List<SpawnableItem>();
        foreach (var item in items)
            if (currentScore >= item.minScoreRequired)
                validItems.Add(item);

        if (validItems.Count == 0) return null;

        // Normalize spawn chances
        float totalChance = 0f;
        foreach (var item in validItems)
            totalChance += Mathf.Max(0f, item.spawnChance);

        float roll = Random.Range(0f, totalChance);
        float cumulative = 0f;

        foreach (var item in validItems)
        {
            cumulative += Mathf.Max(0f, item.spawnChance);
            if (roll <= cumulative)
                return item.prefab;
        }

        return validItems[validItems.Count - 1].prefab;
    }

    private void StartSpawning()
    {
        isSpawning = true;
    }

    private void StopSpawning()
    {
        isSpawning = false;
    }

    private void SpawnSpecialPrefab()
    {
        if (!hasBeenCreated)
        {
            Instantiate(decisionPlatformPrefab, decisionSpawnPoint.position, decisionSpawnPoint.rotation);
            hasBeenCreated = true;
        }
    }

    private void ContinueSpawning()
    {
        hasBeenCreated = false;
        isSpawning = true;
        spawnTimer = 0f;
    }

    private int GetValidSpawnPoint(List<int> usedIndices)
    {
        for (int attempts = 0; attempts < 20; attempts++)
        {
            int randPoint = Random.Range(0, spawnPoints.Length);
            if (!usedIndices.Contains(randPoint) && consecutiveCounts[randPoint] < maxConsecutiveSpawns)
                return randPoint;
        }

        int minCount = int.MaxValue;
        int fallbackPoint = -1;
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (!usedIndices.Contains(i) && consecutiveCounts[i] < minCount)
            {
                minCount = consecutiveCounts[i];
                fallbackPoint = i;
            }
        }
        return fallbackPoint;
    }

}
