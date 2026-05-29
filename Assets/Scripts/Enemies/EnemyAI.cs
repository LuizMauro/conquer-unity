using UnityEngine;
using UnityEngine.AI;
using ConquerOnline.Core;
using ConquerOnline.Data;
using ConquerOnline.Combat;
using ConquerOnline.Items;

namespace ConquerOnline.Enemies
{
    /// <summary>
    /// Enemy AI with patrol, chase, and attack behaviors.
    /// 3D version using NavMeshAgent.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyAI : MonoBehaviour
    {
        [Header("Enemy Data")]
        [SerializeField] private EnemyData enemyData;

        private Damageable _damageable;
        private NavMeshAgent _agent;
        private Renderer _renderer;

        // State
        private enum EnemyState { Idle, Patrol, Chase, Attack, Dead }
        private EnemyState _currentState = EnemyState.Idle;

        // Patrol
        private Vector3 _spawnPosition;
        private Vector3 _patrolTarget;
        private float _patrolWaitTimer = 0f;
        private float _patrolWaitDuration = 2f;

        // Combat
        private Transform _playerTarget;
        private float _attackTimer = 0f;

        public EnemyData Data => enemyData;
        public bool IsDead => _damageable != null && _damageable.IsDead;

        private void Awake()
        {
            _damageable = GetComponent<Damageable>();
            _agent = GetComponent<NavMeshAgent>();
            _renderer = GetComponentInChildren<Renderer>();
        }

        private void Start()
        {
            _spawnPosition = transform.position;

            if (enemyData != null)
            {
                Initialize(enemyData);
            }
        }

        /// <summary>
        /// Initialize enemy with data from ScriptableObject.
        /// </summary>
        public void Initialize(EnemyData data)
        {
            enemyData = data;
            _damageable.Initialize(data.maxHP);

            // Configure NavMeshAgent
            _agent.speed = data.moveSpeed;
            _agent.angularSpeed = 360f;
            _agent.acceleration = 15f;
            _agent.stoppingDistance = data.attackRange * 0.8f;

            if (_renderer != null)
                _renderer.material.color = data.spriteColor;

            gameObject.name = data.enemyName;

            _damageable.OnDeath += OnDeath;

            switch (data.behavior)
            {
                case EnemyBehavior.Patrol:
                    _currentState = EnemyState.Patrol;
                    SetNewPatrolTarget();
                    break;
                case EnemyBehavior.Aggressive:
                case EnemyBehavior.Stationary:
                    _currentState = EnemyState.Idle;
                    break;
            }
        }

        private void Update()
        {
            if (IsDead) return;

            FindPlayer();

            switch (_currentState)
            {
                case EnemyState.Idle:
                    UpdateIdle();
                    break;
                case EnemyState.Patrol:
                    UpdatePatrol();
                    break;
                case EnemyState.Chase:
                    UpdateChase();
                    break;
                case EnemyState.Attack:
                    UpdateAttack();
                    break;
            }
        }

        private void FindPlayer()
        {
            if (_playerTarget == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    _playerTarget = player.transform;
            }
        }

        #region State Updates

        private void UpdateIdle()
        {
            if (_playerTarget == null) return;

            float distToPlayer = Vector3.Distance(transform.position, _playerTarget.position);

            if (distToPlayer <= enemyData.detectionRange)
            {
                _currentState = EnemyState.Chase;
            }
            else if (enemyData.behavior == EnemyBehavior.Patrol)
            {
                _patrolWaitTimer += Time.deltaTime;
                if (_patrolWaitTimer >= _patrolWaitDuration)
                {
                    _patrolWaitTimer = 0f;
                    _currentState = EnemyState.Patrol;
                    SetNewPatrolTarget();
                }
            }
        }

        private void UpdatePatrol()
        {
            if (_playerTarget != null)
            {
                float distToPlayer = Vector3.Distance(transform.position, _playerTarget.position);
                if (distToPlayer <= enemyData.detectionRange)
                {
                    _currentState = EnemyState.Chase;
                    return;
                }
            }

            if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
            {
                _currentState = EnemyState.Idle;
                _patrolWaitTimer = 0f;
            }
        }

        private void UpdateChase()
        {
            if (_playerTarget == null)
            {
                _currentState = EnemyState.Patrol;
                return;
            }

            if (!_agent.enabled || !_agent.isOnNavMesh) return;

            float distToPlayer = Vector3.Distance(transform.position, _playerTarget.position);
            float distToSpawn = Vector3.Distance(transform.position, _spawnPosition);

            if (distToSpawn > enemyData.chaseRange)
            {
                _currentState = EnemyState.Patrol;
                _agent.SetDestination(_spawnPosition);
                return;
            }

            if (distToPlayer <= enemyData.attackRange)
            {
                _currentState = EnemyState.Attack;
                _agent.isStopped = true;
                return;
            }

            _agent.isStopped = false;
            _agent.SetDestination(_playerTarget.position);
        }

        private void UpdateAttack()
        {
            if (_playerTarget == null)
            {
                _currentState = EnemyState.Idle;
                _agent.isStopped = false;
                return;
            }

            float distToPlayer = Vector3.Distance(transform.position, _playerTarget.position);

            if (distToPlayer > enemyData.attackRange * 1.5f)
            {
                _currentState = EnemyState.Chase;
                _agent.isStopped = false;
                return;
            }

            // Face player
            Vector3 lookDir = _playerTarget.position - transform.position;
            lookDir.y = 0;
            if (lookDir.magnitude > 0.1f)
                transform.rotation = Quaternion.LookRotation(lookDir);

            // Attack timer
            _attackTimer += Time.deltaTime;
            if (_attackTimer >= 1f / enemyData.attackSpeed)
            {
                _attackTimer = 0f;
                PerformAttack();
            }
        }

        #endregion

        private void PerformAttack()
        {
            if (_playerTarget == null) return;

            var playerStats = _playerTarget.GetComponent<Player.PlayerStats>();
            if (playerStats != null && !playerStats.IsDead)
            {
                playerStats.TakeDamage(enemyData.attack, enemyData.enemyName);
            }
        }

        private void SetNewPatrolTarget()
        {
            Vector2 randomCircle = Random.insideUnitCircle * enemyData.patrolRadius;
            _patrolTarget = _spawnPosition + new Vector3(randomCircle.x, 0, randomCircle.y);

            NavMeshHit navHit;
            if (NavMesh.SamplePosition(_patrolTarget, out navHit, enemyData.patrolRadius, NavMesh.AllAreas))
            {
                _agent.isStopped = false;
                _agent.SetDestination(navHit.position);
            }
        }

        private void OnDeath(GameObject killer)
        {
            _currentState = EnemyState.Dead;

            // Stop and disable agent safely
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.isStopped = true;
                _agent.ResetPath();
            }
            if (_agent != null)
                _agent.enabled = false;

            // Grant XP
            if (killer != null)
            {
                var playerStats = killer.GetComponent<Player.PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.AddExperience(enemyData.experienceReward);
                    GameEvents.OnEnemyKilled?.Invoke(enemyData.enemyName);
                    GameEvents.LogCombat($"{enemyData.enemyName} derrotado! +{enemyData.experienceReward} XP", Color.yellow);
                }
            }

            // Drop items
            DropItems();

            // Disable collider and fade
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = false;

            StartCoroutine(DeathFade());
        }

        private void DropItems()
        {
            if (enemyData.dropTable == null) return;

            foreach (var drop in enemyData.dropTable)
            {
                if (drop.item == null) continue;

                if (Random.value <= drop.dropChance)
                {
                    int quantity = Random.Range(drop.minQuantity, drop.maxQuantity + 1);
                    for (int i = 0; i < quantity; i++)
                    {
                        Vector2 offset = Random.insideUnitCircle * 0.8f;
                        Vector3 dropPos = transform.position + new Vector3(offset.x, 0.5f, offset.y);
                        SpawnItem(drop.item, dropPos);
                    }
                }
            }
        }

        private void SpawnItem(ItemData itemData, Vector3 position)
        {
            var itemGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            itemGO.name = $"Item_{itemData.itemName}";
            itemGO.transform.position = position;
            itemGO.transform.localScale = Vector3.one * 0.3f;

            var renderer = itemGO.GetComponent<Renderer>();
            renderer.material.color = itemData.itemColor;

            var col = itemGO.GetComponent<Collider>();
            col.isTrigger = true;

            // Add a small sphere collider for pickup
            var sphereCol = itemGO.GetComponent<SphereCollider>();
            if (sphereCol != null) sphereCol.radius = 1.5f;

            var itemWorld = itemGO.AddComponent<ItemWorld>();
            itemWorld.Initialize(itemData);
        }

        private System.Collections.IEnumerator DeathFade()
        {
            float timer = 0f;
            float fadeDuration = 1.5f;

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                if (_renderer != null)
                {
                    Color c = _renderer.material.color;
                    c.a = 1f - (timer / fadeDuration);
                    _renderer.material.color = c;
                }
                // Sink into ground
                transform.position += Vector3.down * Time.deltaTime * 0.3f;
                yield return null;
            }

            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (_damageable != null)
                _damageable.OnDeath -= OnDeath;
        }
    }
}
