using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAISpawner : MonoBehaviour
{
    public static EnemyAISpawner Instance { get; private set; }

    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform playerTransform;

    [SerializeField] private float spawnInterval;
    [SerializeField] private int maxEnemyCount;
    [SerializeField] private int enemiesPerSpawn;

    [SerializeField] private float minSpawnDistance;
    [SerializeField] private float maxSpawnDistance;
    [SerializeField] private float spawnAngleArc;

    [SerializeField] private float enemyRadius;
    [SerializeField] private LayerMask layerMask;

    [SerializeField] private float spawnAttempts;

    private float spawnTimer;

    private Collider[] overlapHit = new Collider[5];

    public event Action<int> OnEnemyCountChanged;
    public int CurrentEnemyCount { get; private set; } = 0;

    public float SpawnInterval
    {
        get => spawnInterval;
        set => spawnInterval = Mathf.Max(0.1f, value); 
    }

    public int MaxEnemyCount
    {
        get => maxEnemyCount;
        set => maxEnemyCount = Mathf.Max(1, value);
    }

    public int EnemiesPerSpawn
    {
        get => enemiesPerSpawn;
        set => enemiesPerSpawn = Mathf.Max(1, value);
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if(playerTransform == null)
        {
            GameObject target = GameObject.FindGameObjectWithTag("Player");
            if (target != null) { playerTransform = target.transform; }
        }
    }

    void Update()
    {
        if (playerTransform == null || enemyPrefab == null) return;

        if (CurrentEnemyCount >= maxEnemyCount) return;

        spawnTimer += Time.deltaTime;
        if(spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawnBatch();
        }
    }

    private bool TryGetSpawnPosition(out Vector3 result)
    {
        result = Vector3.zero;

        float randomAngle = UnityEngine.Random.Range(-spawnAngleArc, spawnAngleArc);
        Vector3 direction = Quaternion.Euler(0, randomAngle, 0) * playerTransform.forward;
        Vector3 randomPoint = playerTransform.position + 
            (direction * UnityEngine.Random.Range(minSpawnDistance, maxSpawnDistance));

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
        {
            int count = Physics.OverlapSphereNonAlloc(hit.position, enemyRadius, overlapHit, layerMask);
            if (count == 0)
            {
                result = hit.position;
                return true;
            }
        }
        return false;
    }

    private void TrySpawnBatch()
    {
        int spawnedInThisBatch = 0;

        for (int i = 0; i < enemiesPerSpawn; i++)
        {
            if (CurrentEnemyCount >= maxEnemyCount) break;

            if (TrySpawnSingleEnemy())
            {
                spawnedInThisBatch++;
            }
        }
    }

    private bool TrySpawnSingleEnemy()
    {
        for(int i = 0; i < spawnAttempts; i++)
        {
            if(TryGetSpawnPosition(out Vector3 spawnPosition))
            {
                SpawnEnemyAt(spawnPosition);
                return true;
            }
        }return false;
    }

    private void SpawnEnemyAt(Vector3 pos)
    {
        Vector3 lookDirection = (playerTransform.position - pos).normalized;
        lookDirection.y = 0;

        Quaternion spawnRotation = (lookDirection != Vector3.zero) ? 
            Quaternion.LookRotation(lookDirection) : Quaternion.identity;

        GameObject newEnemy = ObjectPoolManager.Instance.GetFromPool(enemyPrefab, pos, spawnRotation    );

        if (newEnemy.TryGetComponent<HealthSystem>(out var enemyHealth))
        {
            void HandleEnemyDeath()
            {
                enemyHealth.OnDeath -= HandleEnemyDeath;
                OnEnemyDied();
            }

            enemyHealth.OnDeath -= HandleEnemyDeath;
            enemyHealth.OnDeath += HandleEnemyDeath;
        }

        CurrentEnemyCount++;
        OnEnemyCountChanged?.Invoke(CurrentEnemyCount);
    }

    private void OnEnemyDied()
    {
        CurrentEnemyCount = Mathf.Max(0, CurrentEnemyCount - 1);
        OnEnemyCountChanged?.Invoke(CurrentEnemyCount);
    }
}
