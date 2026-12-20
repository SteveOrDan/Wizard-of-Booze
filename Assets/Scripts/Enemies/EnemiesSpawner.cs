using System;
using System.Collections.Generic;
using Drinks;
using Enemies.ScriptableObjects;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

namespace Enemies
{
    [Serializable]
    public struct EnemyInWave
    {
        public EnemyScrObj enemyScrObj;
        public float spawnWeight;
    }
    
    public class EnemiesSpawner : MonoBehaviour
    {
        private const int MAX_ENEMIES = 20;
        private const float SPAWN_RADIUS = 19f; // Orthographic size = 7 sees up to 17.5 units => 2.5 units per ortho size unit
        private const float OUTER_SPAWN_RADIUS = 24f;
        
        [SerializeField] DamagePopupsManager damagePopupsManager;
        
        [SerializeField] private Transform playerTransform;

        [SerializeField] private Transform enemiesParent;
        [SerializeField] private float timeToSpawn;
        
        [Header("Enemy settings")]
        [SerializeField] private List<EnemyInWave> waveData;
        
        [Header("Drinks")]
        [SerializeField] private DrinkPickup drinkPickupPrefab;
        [SerializeField] private DrinkScrObj[] drinks;
        [SerializeField, Range(0f, 1f)] private float drinkDropChance = 0.15f;

        private float _timer;
        private int _enemiesAlive;
        
        private readonly Dictionary<Enemy, ObjectPool<Enemy>> _pools = new();

        private void Update()
        {
            if (_enemiesAlive >= MAX_ENEMIES)
                return;
            
            _timer += Time.deltaTime;
            
            if (_timer >= timeToSpawn)
            {
                SpawnEnemy(DecideEnemyToSpawn());
                _timer = 0;
            }
        }

        private EnemyScrObj DecideEnemyToSpawn()
        {
            float totalWeight = 0;
            
            foreach (var enemy in waveData)
            {
                totalWeight += enemy.spawnWeight;
            }

            float rng = Random.Range(0f, totalWeight);

            float cumulativeWeight = 0f;
            foreach (var enemy in waveData)
            {
                if (cumulativeWeight + enemy.spawnWeight > rng)
                {
                    return enemy.enemyScrObj;
                }
                
                cumulativeWeight += enemy.spawnWeight;
            }

            Debug.LogWarning("No enemy in range found to spawn. Default to first");
            
            return waveData?[0].enemyScrObj;
        }

        private void SpawnEnemy(EnemyScrObj data)
        {
            float angle = Random.Range(0, 2f * Mathf.PI);
            float distance = Random.Range(SPAWN_RADIUS, OUTER_SPAWN_RADIUS);

            Vector3 position = new Vector3(distance * Mathf.Cos(angle), 0, distance * Mathf.Sin(angle));

            Enemy enemy = PoolFor(data.prefab).Get();
            
            enemy.transform.SetPositionAndRotation(position + playerTransform.position, Quaternion.identity);
            enemy.SetUp(playerTransform, data, damagePopupsManager);
            enemy.gameObject.SetActive(true);
            Physics.SyncTransforms();
            
            _enemiesAlive++;
        }

        private ObjectPool<Enemy> PoolFor(Enemy prefab)
        {
            if (_pools.TryGetValue(prefab, out var pool))
                return pool;

            pool = new ObjectPool<Enemy>(
                createFunc: () =>
                {
                    Enemy enemy = Instantiate(prefab, enemiesParent);
                    
                    enemy.OnDeath += e =>
                    {
                        damagePopupsManager.Forget(e);
                        TryDropDrink(e.transform.position);
                        _pools[prefab].Release(e);
                    };
                    
                    return enemy;
                },
                actionOnRelease: e =>
                {
                    _enemiesAlive--;
                    e.gameObject.SetActive(false);
                }
            );

            _pools.Add(prefab, pool);
            return pool;
        }
        
        private void TryDropDrink(Vector3 position)
        {
            if (Random.value >= drinkDropChance)
                return;

            Instantiate(drinkPickupPrefab, position + Vector3.up, Quaternion.identity)
                .SetUp(drinks[Random.Range(0, drinks.Length)]);
        }
    }
}
