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

        spawnTimer += Time.deltaTime;
        if(spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            TrySpawnEnemy();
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

    private void TrySpawnEnemy()
    {
        for(int i = 0; i < spawnAttempts; i++)
        {
            if(TryGetSpawnPosition(out Vector3 spawnPosition))
            {
                SpawnEnemyAt(spawnPosition);

                // Update EVENT for UI 
                CurrentEnemyCount++;
                OnEnemyCountChanged?.Invoke(CurrentEnemyCount);
            }
        }
    }

    private void SpawnEnemyAt(Vector3 pos)
    {
        Vector3 lookDirection = (playerTransform.position - transform.position).normalized;
        lookDirection.y = 0;
        Quaternion spawnRotation = (lookDirection != Vector3.zero) ? 
            Quaternion.LookRotation(lookDirection) : Quaternion.identity;

        GameObject newEnemy = Instantiate(enemyPrefab, pos, spawnRotation);
    }
}
