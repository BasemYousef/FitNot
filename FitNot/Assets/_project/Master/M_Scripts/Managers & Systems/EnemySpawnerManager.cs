using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Youssef;

public class EnemySpawnerManager : MonoBehaviour
{
    #region Serialized Private Variables
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform player;
    [SerializeField] private SpawnerManager spawnerManager;
    [SerializeField] private float playerRadius = 15f;
    [SerializeField] private int maxEnemyCount = 15;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private EnemyData[] enemyDataArray;
    [SerializeField] private GameObject spawnEffect;
    #endregion

    #region Private Variables
    private List<GameObject> activeEnemies = new List<GameObject>();
    private int currentWave = 0;
    private float previousHealthMultiplier = 1f;
    private int enemyLayerIndex;
    #endregion

    private void Start()
    {
        // enemyLayer is a bitmask, but GameObject.layer wants the index of the set bit
        enemyLayerIndex = enemyLayer.value == 0 ? 0 : Mathf.RoundToInt(Mathf.Log(enemyLayer.value, 2));
        previousHealthMultiplier = GetHealthMultiplier();

        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        yield return new WaitForSeconds(spawnerManager.waveCooldown);
        while (true)
        {
            currentWave++;

            int enemyCount = DayTracker.Instance.Day * spawnerManager.enemyIncreasePerWave;

            for (int i = 0; i < enemyCount; i++)
            {
                int index = Random.Range(0, enemyPrefabs.Length);
                if (activeEnemies.Count >= maxEnemyCount) break;

                if (!TryGetSpawnPosition(out Vector3 spawnPosition)) continue;

                GameObject enemyPrefab = enemyPrefabs[index];
                EnemyData enemyData = enemyDataArray[index];
                GameObject spawnedEffect = Instantiate(spawnEffect, spawnPosition + Vector3.up*.5f, spawnEffect.gameObject.transform.rotation);
                spawnedEffect.layer = enemyLayerIndex;
                yield return new WaitForSeconds(2f);
                GameObject spawnedEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
                spawnedEnemy.layer = enemyLayerIndex;
                HealthManager enemyHealthManager = spawnedEnemy.GetComponent<HealthManager>();
                enemyHealthManager.SetMaxHealth(enemyData.maxHealth * GetHealthMultiplier()) ;
                activeEnemies.Add(spawnedEnemy);
                yield return new WaitForSeconds(3f);
                Destroy(spawnedEffect);
            }
            activeEnemies.Clear();
            yield return new WaitForSeconds(spawnerManager.waveCooldown);
        }
    }
    
    // A random point on the ring can fall off the baked NavMesh, and an enemy there never gets an active agent, so snap to the mesh.
    private bool TryGetSpawnPosition(out Vector3 position)
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(spawnerManager.minSpawnRadius, spawnerManager.maxSpawnRadius);
            Vector3 candidate = player.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                position = hit.position;
                return true;
            }
        }
        position = default;
        return false;
    }

    private void Update()
    {
        // new spawns get the multiplier in SpawnEnemies; this rescales enemies already alive when it steps up every 10 days
        float multiplier = GetHealthMultiplier();
        if (Mathf.Approximately(multiplier, previousHealthMultiplier)) return;

        float ratio = multiplier / previousHealthMultiplier;
        previousHealthMultiplier = multiplier;

        foreach (HealthManager enemy in FindObjectsByType<HealthManager>(FindObjectsInactive.Exclude))
        {
            if (enemy.isPlayer || enemy.isDead) continue;
            float health = enemy.health * ratio; // keep damage taken, SetMaxHealth refills to full
            enemy.SetMaxHealth(enemy.startingHealth * ratio);
            enemy.health = health;
            if (enemy.healthBar != null) enemy.healthBar.value = health;
        }
    }

    private float GetHealthMultiplier()
    {
        int currentDay = DayTracker.Instance.Day;
        int multiplierInterval = 10;
        float multiplierValue = 1.1f;

        int multiplierCount = Mathf.FloorToInt((currentDay - 1) / multiplierInterval);
        return Mathf.Pow(multiplierValue, multiplierCount);
    }
}
