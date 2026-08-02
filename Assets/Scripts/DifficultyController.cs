using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DifficultyController : MonoBehaviour
{
    [SerializeField] private EnemyAISpawner spawner;

    [SerializeField] private float timeToMaxDifficulty = 200f;
    [SerializeField] private float startInterval;
    [SerializeField] private float minInterval;
    [SerializeField] private int startMaxEnemies;
    [SerializeField] private int maxEnemiesLimit;
    [SerializeField] private int startEnemyPerSpawn;
    [SerializeField] private int maxEnemyPerSpawn;

    private float elapsedTime = 0f;

    // Start is called before the first frame update
    void Start()
    {
        if (spawner == null)
        {
            spawner = EnemyAISpawner.Instance;
        }

        ApplyDifficulty(0f);
    }

    // Update is called once per frame
    void Update()
    {
        if (spawner == null) return;

        elapsedTime += Time.deltaTime;

        float progress = (timeToMaxDifficulty > 0f) ? 
            Mathf.Clamp01(elapsedTime / timeToMaxDifficulty) : 1f;

        ApplyDifficulty(progress);
    }

    private void ApplyDifficulty(float progress)
    {
        spawner.SpawnInterval = Mathf.Lerp(startInterval, minInterval, progress);

        spawner.MaxEnemyCount = Mathf.RoundToInt(Mathf.Lerp(startMaxEnemies, maxEnemiesLimit, progress));

        spawner.EnemiesPerSpawn = Mathf.RoundToInt(Mathf.Lerp(startEnemyPerSpawn, maxEnemyPerSpawn, progress));
    }

    public void ResetDifficulty()
    {
        elapsedTime = 0f;
        ApplyDifficulty(0f);
    }
}
