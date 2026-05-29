using UnityEngine;
using UnityEngine.AI;
using ConquerOnline.Data;
using ConquerOnline.Combat;

namespace ConquerOnline.Enemies
{
    /// <summary>
    /// Spawns enemies in a defined area with configurable parameters.
    /// 3D version using NavMesh sampling for valid spawn positions.
    /// </summary>
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private EnemyData enemyData;
        [SerializeField] private int maxEnemies = 50;
        [SerializeField] private float spawnRadius = 8f;
        [SerializeField] private float spawnInterval = 6f;
        [SerializeField] private float initialSpawnDelay = 1f;

        private int _currentEnemyCount = 0;
        private float _spawnTimer = 0f;

        private void Start()
        {
            _spawnTimer = -initialSpawnDelay;
            SpawnInitialEnemies();
        }

        private void Update()
        {
            if (_currentEnemyCount >= maxEnemies) return;

            _spawnTimer += Time.deltaTime;
            if (_spawnTimer >= spawnInterval)
            {
                _spawnTimer = 0f;
                SpawnEnemy();
            }
        }

        private void SpawnInitialEnemies()
        {
            for (int i = 0; i < maxEnemies; i++)
            {
                SpawnEnemy();
            }
        }

        private void SpawnEnemy()
        {
            if (_currentEnemyCount >= maxEnemies) return;
            if (enemyData == null) return;

            // Find valid NavMesh position
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            Vector3 randomPos = transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);

            NavMeshHit navHit;
            if (!NavMesh.SamplePosition(randomPos, out navHit, spawnRadius, NavMesh.AllAreas))
            {
                navHit.position = transform.position;
            }

            GameObject enemyGO;

            if (enemyData.prefab != null)
            {
                enemyGO = Instantiate(enemyData.prefab, navHit.position, Quaternion.identity, transform);
            }
            else
            {
                enemyGO = CreatePlaceholderEnemy(navHit.position);
            }

            var enemyAI = enemyGO.GetComponent<EnemyAI>();
            if (enemyAI == null)
                enemyAI = enemyGO.AddComponent<EnemyAI>();

            enemyAI.Initialize(enemyData);

            _currentEnemyCount++;
            var damageable = enemyGO.GetComponent<Damageable>();
            if (damageable != null)
            {
                damageable.OnDeath += (killer) => _currentEnemyCount--;
            }
        }

        private GameObject CreatePlaceholderEnemy(Vector3 position)
        {
            // Create capsule as enemy placeholder
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = enemyData.enemyName;
            go.transform.position = position;
            go.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            go.transform.SetParent(transform);
            go.tag = "Enemy";

            // Color
            var renderer = go.GetComponent<Renderer>();
            renderer.material.color = enemyData.spriteColor;

            // NavMeshAgent
            var agent = go.AddComponent<NavMeshAgent>();
            agent.speed = enemyData.moveSpeed;
            agent.angularSpeed = 360f;
            agent.radius = 0.4f;
            agent.height = 2f;

            // Damageable
            go.AddComponent<Damageable>();

            return go;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, spawnRadius);
        }
    }
}
