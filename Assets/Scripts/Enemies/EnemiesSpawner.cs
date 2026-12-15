using System.Collections.Generic;
using Enemies.ScriptableObjects;
using UnityEngine;
using UnityEngine.Pool;

namespace Enemies
{
    public class EnemiesSpawner : MonoBehaviour
    {
        private const int MAX_ENEMIES = 20;
        private const float SPAWN_RADIUS = 19f; // Orthographic size = 7 sees up to 17.5 units => 2.5 units per ortho size unit
        private const float OUTER_SPAWN_RADIUS = 24f;
        
        [SerializeField] private Transform playerTransform;

        [SerializeField] private Transform enemiesParent;
        [SerializeField] private float timeToSpawn;
        
        [Header("Enemy settings")]
        [SerializeField] private EnemyScrObj enemyScrObj;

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
                SpawnEnemy(enemyScrObj);
                _timer = 0;
            }
        }

        private void SpawnEnemy(EnemyScrObj data)
        {
            float angle = Random.Range(0, 2f * Mathf.PI);
            float distance = Random.Range(SPAWN_RADIUS, OUTER_SPAWN_RADIUS);

            Vector3 position = new Vector3(distance * Mathf.Cos(angle), 0, distance * Mathf.Sin(angle));

            Enemy enemy = PoolFor(data.prefab).Get();
            
            enemy.transform.SetPositionAndRotation(position + playerTransform.position, Quaternion.identity);
            enemy.SetUp(playerTransform, data);
            enemy.gameObject.SetActive(true);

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
                    enemy.OnDeath += e => _pools[prefab].Release(e);
                    return enemy;
                },
                actionOnRelease: e =>
                {
                    _enemiesAlive--;
                    e.gameObject.SetActive(false);
                });

            _pools.Add(prefab, pool);
            return pool;
        }
    }
}
