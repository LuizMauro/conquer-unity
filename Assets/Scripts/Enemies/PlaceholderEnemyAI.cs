using UnityEngine;
using UnityEngine.AI;
using ConquerOnline.Core;
using ConquerOnline.Combat;
using ConquerOnline.Player;

namespace ConquerOnline.Enemies
{
    /// <summary>
    /// Simplified enemy AI that works without EnemyData ScriptableObject.
    /// 3D version using NavMeshAgent.
    /// </summary>
    [RequireComponent(typeof(Damageable))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class PlaceholderEnemyAI : MonoBehaviour
    {
        private string _enemyName;
        private int _attack;
        private int _xpReward;
        private float _moveSpeed;
        private float _detectionRange;
        private float _attackRange = 2f;
        private float _patrolRadius = 5f;

        private Damageable _damageable;
        private NavMeshAgent _agent;
        private Renderer _renderer;
        private Transform _player;

        private enum State { Idle, Patrol, Chase, Attack }
        private State _state = State.Idle;

        private Vector3 _spawnPos;
        private float _stateTimer = 0f;
        private float _attackTimer = 0f;

        public void Initialize(string name, int attack, int xpReward, float moveSpeed, float detectionRange)
        {
            _enemyName = name;
            _attack = attack;
            _xpReward = xpReward;
            _moveSpeed = moveSpeed;
            _detectionRange = detectionRange;
        }

        private void Start()
        {
            _damageable = GetComponent<Damageable>();
            _agent = GetComponent<NavMeshAgent>();
            _renderer = GetComponentInChildren<Renderer>();
            _spawnPos = transform.position;

            if (_agent != null)
            {
                _agent.speed = _moveSpeed;
                _agent.angularSpeed = 360f;
                _agent.stoppingDistance = _attackRange * 0.8f;
            }

            _damageable.OnDeath += OnDeath;

            SetNewPatrolTarget();
            _state = State.Patrol;
        }

        private void Update()
        {
            if (_damageable.IsDead) return;

            FindPlayer();
            _stateTimer += Time.deltaTime;

            switch (_state)
            {
                case State.Idle:
                    if (_stateTimer > 2f)
                    {
                        _state = State.Patrol;
                        SetNewPatrolTarget();
                        _stateTimer = 0f;
                    }
                    CheckPlayerDetection();
                    break;

                case State.Patrol:
                    if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
                    {
                        _state = State.Idle;
                        _stateTimer = 0f;
                    }
                    CheckPlayerDetection();
                    break;

                case State.Chase:
                    Chase();
                    break;

                case State.Attack:
                    Attack();
                    break;
            }
        }

        private void FindPlayer()
        {
            if (_player == null)
            {
                var p = GameObject.FindGameObjectWithTag("Player");
                if (p != null) _player = p.transform;
            }
        }

        private void CheckPlayerDetection()
        {
            if (_player == null) return;
            float dist = Vector3.Distance(transform.position, _player.position);
            if (dist <= _detectionRange)
            {
                _state = State.Chase;
            }
        }

        private void Chase()
        {
            if (_player == null)
            {
                _state = State.Patrol;
                return;
            }

            float distToPlayer = Vector3.Distance(transform.position, _player.position);
            float distToSpawn = Vector3.Distance(transform.position, _spawnPos);

            if (distToSpawn > 15f || distToPlayer > _detectionRange * 2f)
            {
                _state = State.Patrol;
                _agent.SetDestination(_spawnPos);
                return;
            }

            if (distToPlayer <= _attackRange)
            {
                _state = State.Attack;
                _agent.isStopped = true;
                return;
            }

            _agent.isStopped = false;
            _agent.SetDestination(_player.position);
        }

        private void Attack()
        {
            if (_player == null)
            {
                _state = State.Idle;
                _agent.isStopped = false;
                return;
            }

            float dist = Vector3.Distance(transform.position, _player.position);
            if (dist > _attackRange * 1.5f)
            {
                _state = State.Chase;
                _agent.isStopped = false;
                return;
            }

            // Face player
            Vector3 lookDir = _player.position - transform.position;
            lookDir.y = 0;
            if (lookDir.magnitude > 0.1f)
                transform.rotation = Quaternion.LookRotation(lookDir);

            _attackTimer += Time.deltaTime;
            if (_attackTimer >= 1.2f)
            {
                _attackTimer = 0f;
                var playerStats = _player.GetComponent<PlayerStats>();
                if (playerStats != null && !playerStats.IsDead)
                {
                    playerStats.TakeDamage(_attack, _enemyName);
                }
            }
        }

        private void OnDeath(GameObject killer)
        {
            // Stop and disable agent safely
            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.isStopped = true;
                _agent.ResetPath();
            }
            if (_agent != null)
                _agent.enabled = false;

            if (killer != null)
            {
                var stats = killer.GetComponent<PlayerStats>();
                if (stats != null)
                {
                    stats.AddExperience(_xpReward);
                    GameEvents.OnEnemyKilled?.Invoke(_enemyName);
                    GameEvents.LogCombat($"{_enemyName} derrotado! +{_xpReward} XP", Color.yellow);
                }
            }

            // Drop items
            if (Random.value < 0.4f)
                SpawnDropItem(Color.green, "Pocao de Vida");
            if (Random.value < 0.3f)
                SpawnDropItem(Color.blue, "Pocao de Mana");
            if (Random.value < 0.6f)
                SpawnDropItem(Color.white, "Silver");

            GetComponent<Collider>().enabled = false;
            StartCoroutine(FadeAndDestroy());
        }

        private void SpawnDropItem(Color color, string itemName)
        {
            Vector2 offset = Random.insideUnitCircle * 0.5f;
            Vector3 dropPos = transform.position + new Vector3(offset.x, 0.3f, offset.y);

            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = $"Drop_{itemName}";
            go.transform.position = dropPos;
            go.transform.localScale = Vector3.one * 0.25f;

            var renderer = go.GetComponent<Renderer>();
            renderer.material.color = color;

            var col = go.GetComponent<Collider>();
            col.isTrigger = true;

            var pickup = go.AddComponent<SimplePickup>();
            pickup.Initialize(itemName);

            Destroy(go, 20f);
        }

        private System.Collections.IEnumerator FadeAndDestroy()
        {
            float timer = 0f;

            while (timer < 1.5f)
            {
                timer += Time.deltaTime;
                transform.position += Vector3.down * Time.deltaTime * 0.3f;
                if (_renderer != null)
                {
                    Color c = _renderer.material.color;
                    c.a = 1f - (timer / 1.5f);
                    _renderer.material.color = c;
                }
                yield return null;
            }

            Destroy(gameObject);
        }

        private void SetNewPatrolTarget()
        {
            Vector2 randomCircle = Random.insideUnitCircle * _patrolRadius;
            Vector3 target = _spawnPos + new Vector3(randomCircle.x, 0, randomCircle.y);

            NavMeshHit navHit;
            if (NavMesh.SamplePosition(target, out navHit, _patrolRadius, NavMesh.AllAreas))
            {
                _agent.isStopped = false;
                _agent.SetDestination(navHit.position);
            }
        }

        private void OnDestroy()
        {
            if (_damageable != null)
                _damageable.OnDeath -= OnDeath;
        }
    }

    /// <summary>
    /// Simple pickup component for dropped items without ItemData.
    /// 3D version.
    /// </summary>
    public class SimplePickup : MonoBehaviour
    {
        private string _itemName;
        private bool _collected = false;
        private float _bobTimer = 0f;
        private Vector3 _startPos;

        public void Initialize(string itemName)
        {
            _itemName = itemName;
            _startPos = transform.position;
        }

        private void Update()
        {
            if (_collected) return;

            _bobTimer += Time.deltaTime;
            float yOffset = Mathf.Sin(_bobTimer * 3f) * 0.1f;
            transform.position = new Vector3(_startPos.x, _startPos.y + yOffset, _startPos.z);

            // Slow rotation
            transform.Rotate(Vector3.up, 90f * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_collected) return;
            if (!other.CompareTag("Player")) return;

            Collect();
        }

        public void Collect()
        {
            if (_collected) return;
            _collected = true;

            var inventory = Items.InventoryManager.Instance;
            if (inventory != null)
            {
                switch (_itemName)
                {
                    case "Pocao de Vida":
                        inventory.AddHealthPotion(1);
                        GameEvents.LogCombat("Pocao de Vida coletada.", Color.green);
                        break;
                    case "Pocao de Mana":
                        inventory.AddManaPotion(1);
                        GameEvents.LogCombat("Pocao de Mana coletada.", Color.blue);
                        break;
                    case "Silver":
                        int amount = Random.Range(5, 20);
                        inventory.AddSilver(amount);
                        GameEvents.LogCombat($"+{amount} Silvers.", Color.white);
                        break;
                }
            }

            Destroy(gameObject);
        }
    }
}
