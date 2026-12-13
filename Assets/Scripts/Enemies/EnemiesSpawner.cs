using UnityEngine;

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
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField] private float enemySpeed;

        private float _timer;
        private float _enemiesAlive;

        private void Update()
        {
            if (_enemiesAlive >= MAX_ENEMIES)
                return;
            
            _timer += Time.deltaTime;
            
            if (_timer >= timeToSpawn)
            {
                SpawnEnemy();
                _timer = 0;
            }
        }

        private void SpawnEnemy()
        {
            float angle = Random.Range(0, 2f * Mathf.PI);
            float distance = Random.Range(SPAWN_RADIUS, OUTER_SPAWN_RADIUS);

            Vector3 position = new Vector3(distance * Mathf.Cos(angle), 0, distance * Mathf.Sin(angle));

            Enemy enemy = Instantiate(enemyPrefab, position + playerTransform.position, Quaternion.identity, enemiesParent);
            
            enemy.SetUp(playerTransform, enemySpeed);

            _enemiesAlive++;
        }
    }
}
