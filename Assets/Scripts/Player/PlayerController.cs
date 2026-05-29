using UnityEngine;
using UnityEngine.AI;
using ConquerOnline.Core;
using ConquerOnline.Data;
using ConquerOnline.Combat;
using ConquerOnline.Items;
using ConquerOnline.Systems;

namespace ConquerOnline.Player
{
    /// <summary>
    /// Main player controller handling input, movement, combat, and skill execution.
    /// 3D version with chained jump, proportional height, click light feedback.
    /// Inspired by original Conquer Online jump mechanic.
    /// </summary>
    [RequireComponent(typeof(PlayerStats))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Jump Settings")]
        [SerializeField] private float maxJumpHeight = 3f;
        [SerializeField] private float maxJumpDistance = 15f;
        [SerializeField] private float jumpSpeed = 8f;

        [Header("Click Feedback")]
        [SerializeField] private Color moveLightColor = Color.yellow;
        [SerializeField] private Color attackLightColor = Color.red;
        [SerializeField] private Color skillLightColor = Color.cyan;

        [Header("References")]
        [SerializeField] private Animator animator;

        // Components
        private PlayerStats _stats;
        private SkillManager _skillManager;
        private NavMeshAgent _agent;

        // Jump state (ported from old project)
        private bool _isGrounded = true;
        private bool _isJumping = false;
        private Vector3 _jumpStartPos;
        private Vector3 _jumpEndPos;
        private float _jumpProgress;
        private float _jumpDuration;
        private Quaternion _jumpRotation;

        // Chained jump
        private bool _hasQueuedJump;
        private Vector3 _queuedJumpDestination;

        // Combat state
        private GameObject _targetEnemy;
        private bool _isAttacking = false;
        private float _attackCooldownTimer = 0f;
        private bool _isApproachingEnemy = false;

        // Layer mask to ignore self
        private int _raycastLayerMask;

        // Properties
        public bool IsJumping => _isJumping;
        public PlayerStats Stats => _stats;

        private void Awake()
        {
            _stats = GetComponent<PlayerStats>();
            _agent = GetComponent<NavMeshAgent>();

            if (animator == null)
                animator = GetComponent<Animator>();

            // Ignore player's own layer in raycasts
            _raycastLayerMask = ~(1 << gameObject.layer);
        }

        private void Start()
        {
            // Get SkillManager in Start (it might be added after PlayerController in some setups)
            _skillManager = GetComponent<SkillManager>();
            if (_skillManager == null)
                Debug.LogWarning("[PlayerController] SkillManager nao encontrado no Player!");

            _agent.speed = _stats.MoveSpeed;
        }

        /// <summary>
        /// Lazy getter for SkillManager - finds it if not yet cached.
        /// </summary>
        private SkillManager GetSkillManager()
        {
            if (_skillManager == null)
                _skillManager = GetComponent<SkillManager>();
            return _skillManager;
        }

        private void Update()
        {
            if (_stats.IsDead) return;

            // Handle jump animation/movement first - blocks other actions
            if (_isJumping)
            {
                HandleJumpMovement();
                HandleJumpInput(); // Allow queueing next jump while in air
                return;
            }

            HandleInput();
            HandleMovement();
            HandleAttackCooldown();
            UpdateAnimations();
        }

        private void HandleInput()
        {
            var skillMgr = GetSkillManager();

            // Skill selection (toggle - press again to deselect)
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                Debug.Log($"[Input] Tecla 1 pressionada. SkillManager: {(skillMgr != null ? "OK" : "NULL")}");
                skillMgr?.SelectSkill(0);
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                Debug.Log($"[Input] Tecla 2 pressionada. SkillManager: {(skillMgr != null ? "OK" : "NULL")}");
                skillMgr?.SelectSkill(1);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                Debug.Log($"[Input] Tecla 3 pressionada. SkillManager: {(skillMgr != null ? "OK" : "NULL")}");
                skillMgr?.SelectSkill(2);
            }

            // Item usage
            if (Input.GetKeyDown(KeyCode.Q))
                InventoryManager.Instance?.UseHealthPotion();
            if (Input.GetKeyDown(KeyCode.E))
                InventoryManager.Instance?.UseManaPotion();

            // Right click - Execute selected skill
            if (Input.GetMouseButtonDown(1))
            {
                Debug.Log($"[Input] Botao direito pressionado. Skill selecionada: {(skillMgr != null ? skillMgr.SelectedSkillIndex.ToString() : "skillManager NULL")}");
                HandleRightClick();
            }

            // Left click - Move/Attack/Jump
            if (Input.GetMouseButtonDown(0))
            {
                HandleLeftClick();
            }
        }

        /// <summary>
        /// Allow queueing a jump while currently in mid-air for chained jumps.
        /// </summary>
        private void HandleJumpInput()
        {
            bool ctrlHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            if (Input.GetMouseButtonDown(0) && ctrlHeld)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _raycastLayerMask))
                {
                    ClickLight.Spawn(hit.point, moveLightColor);
                    _hasQueuedJump = true;
                    _queuedJumpDestination = hit.point;
                }
            }
        }

        private void HandleLeftClick()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _raycastLayerMask)) return;

            bool ctrlHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

            // Ctrl+Click = Jump (highest priority)
            if (ctrlHeld && _isGrounded)
            {
                ClickLight.Spawn(hit.point, moveLightColor);
                StartJump(hit.point);
                return;
            }

            // Check if clicked on enemy
            var damageable = hit.collider.GetComponent<Damageable>();
            if (damageable != null && !damageable.IsDead && damageable.IsEnemy)
            {
                ClickLight.Spawn(hit.collider.transform.position, attackLightColor);
                StartAttackingEnemy(hit.collider.gameObject);
                return;
            }

            // Check if clicked on item
            var itemWorld = hit.collider.GetComponent<ItemWorld>();
            if (itemWorld != null)
            {
                ClickLight.Spawn(hit.point, moveLightColor);
                MoveToPosition(hit.point);
                return;
            }

            // Normal movement
            ClickLight.Spawn(hit.point, moveLightColor);
            MoveToPosition(hit.point);
            CancelAttack();
        }

        private void HandleRightClick()
        {
            var skillMgr = GetSkillManager();
            if (skillMgr == null || skillMgr.SelectedSkillIndex < 0) return;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            Vector3 targetPos = transform.position + transform.forward * 5f;
            GameObject target = null;

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _raycastLayerMask))
            {
                targetPos = hit.point;
                ClickLight.Spawn(hit.point, skillLightColor);

                var damageable = hit.collider.GetComponent<Damageable>();
                if (damageable != null && !damageable.IsDead && damageable.IsEnemy)
                {
                    target = hit.collider.gameObject;
                }
            }

            skillMgr.ExecuteSelectedSkill(targetPos, target);
        }

        private void MoveToPosition(Vector3 position)
        {
            if (_isJumping) return;
            if (_agent == null || !_agent.enabled || !_agent.isOnNavMesh)
            {
                Debug.LogWarning("[PlayerController] NavMeshAgent nao esta na NavMesh. NavMesh foi bakeada?");
                return;
            }

            _agent.isStopped = false;
            _agent.stoppingDistance = 0.2f;
            _agent.SetDestination(position);
            _isApproachingEnemy = false;
        }

        private void HandleMovement()
        {
            if (!_isApproachingEnemy) return;
            if (_agent == null || !_agent.enabled || !_agent.isOnNavMesh) return;

            // Update destination if chasing enemy
            if (_targetEnemy != null)
            {
                _agent.SetDestination(_targetEnemy.transform.position);
                _agent.stoppingDistance = _stats.AttackRange;

                // Check if arrived
                if (!_agent.pathPending && _agent.remainingDistance <= _agent.stoppingDistance)
                {
                    PerformNormalAttack();
                }
            }
        }

        #region Jump System (ported from old project Inicio.cs)

        /// <summary>
        /// Start a jump to the destination. Height scales with distance.
        /// </summary>
        private void StartJump(Vector3 destination)
        {
            // Keep on ground plane (don't jump to air)
            Vector3 destinationFlat = new Vector3(destination.x, transform.position.y, destination.z);
            float distance = Vector3.Distance(transform.position, destinationFlat);

            // Clamp distance
            if (distance > maxJumpDistance)
            {
                Vector3 dir = (destinationFlat - transform.position).normalized;
                destinationFlat = transform.position + dir * maxJumpDistance;
            }

            _jumpStartPos = transform.position;
            _jumpEndPos = destinationFlat;
            _jumpDuration = Vector3.Distance(_jumpStartPos, _jumpEndPos) / jumpSpeed;
            _jumpProgress = 0f;
            _isJumping = true;
            _isGrounded = false;

            // Disable agent during jump
            _agent.updateRotation = false;
            _agent.updateUpAxis = false;
            _agent.enabled = false;

            // Face jump direction
            Vector3 jumpDir = new Vector3(_jumpEndPos.x - _jumpStartPos.x, 0f, _jumpEndPos.z - _jumpStartPos.z);
            _jumpRotation = jumpDir != Vector3.zero
                ? Quaternion.LookRotation(jumpDir)
                : transform.rotation;
            transform.rotation = _jumpRotation;

            if (animator != null)
                animator.SetTrigger("Jump");
        }

        private void HandleJumpMovement()
        {
            _jumpProgress += Time.deltaTime / _jumpDuration;

            if (_jumpProgress >= 1f)
            {
                _jumpProgress = 1f;
                transform.position = _jumpEndPos;

                // Chain to next queued jump if any
                if (_hasQueuedJump)
                {
                    _hasQueuedJump = false;
                    StartJump(_queuedJumpDestination);
                    return;
                }

                // Land
                _isJumping = false;
                _isGrounded = true;
                _agent.enabled = true;
                _agent.Warp(_jumpEndPos);
                _agent.ResetPath();
                _agent.velocity = Vector3.zero;
                _agent.updateRotation = true;
                _agent.updateUpAxis = true;
                return;
            }

            // Parabolic arc with height proportional to distance
            float t = _jumpProgress;
            Vector3 horizontalPos = Vector3.Lerp(_jumpStartPos, _jumpEndPos, t);
            float distance = Vector3.Distance(_jumpStartPos, _jumpEndPos);
            float realHeight = maxJumpHeight * Mathf.Clamp01(distance / maxJumpDistance);
            float height = 4f * realHeight * t * (1f - t); // Parabola: peaks at t=0.5

            transform.position = horizontalPos + Vector3.up * height;
            transform.rotation = _jumpRotation;
        }

        #endregion

        #region Combat

        private void StartAttackingEnemy(GameObject enemy)
        {
            _targetEnemy = enemy;
            _isApproachingEnemy = true;
            _agent.isStopped = false;
            _agent.stoppingDistance = _stats.AttackRange;
            _agent.SetDestination(enemy.transform.position);
        }

        private void PerformNormalAttack()
        {
            if (_attackCooldownTimer > 0f) return;
            if (_targetEnemy == null) return;

            var damageable = _targetEnemy.GetComponent<Damageable>();
            if (damageable == null || damageable.IsDead)
            {
                CancelAttack();
                return;
            }

            // Face enemy
            Vector3 lookDir = _targetEnemy.transform.position - transform.position;
            lookDir.y = 0;
            if (lookDir.magnitude > 0.1f)
                transform.rotation = Quaternion.LookRotation(lookDir);

            int damage = _stats.BuffedAttack;

            // Ranged classes shoot projectiles, melee deals direct damage
            var combatType = _stats.ClassInfo != null ? _stats.ClassInfo.combatType : Data.CombatType.Melee;
            Color projectileColor = _stats.ClassInfo != null ? _stats.ClassInfo.classColor : Color.white;

            if (combatType == Data.CombatType.Ranged || combatType == Data.CombatType.Magic)
            {
                // Spawn arrow that homes into enemy
                Vector3 spawnPos = transform.position + Vector3.up;
                ProjectileFactory.SpawnArrow(spawnPos, _targetEnemy.transform, damage, gameObject, projectileColor);
            }
            else
            {
                // Melee: direct damage
                damageable.TakeDamage(damage, gameObject);
            }

            _attackCooldownTimer = 1f / _stats.AttackSpeed;
            _isAttacking = true;

            if (animator != null)
                animator.SetTrigger("Attack");

            GameEvents.OnDamageDealt?.Invoke(damageable.gameObject.name, damage);
        }

        private void HandleAttackCooldown()
        {
            if (_attackCooldownTimer > 0f)
            {
                _attackCooldownTimer -= Time.deltaTime;

                if (_attackCooldownTimer <= 0f && _isAttacking && _targetEnemy != null)
                {
                    var damageable = _targetEnemy.GetComponent<Damageable>();
                    if (damageable != null && !damageable.IsDead)
                    {
                        float dist = Vector3.Distance(transform.position, _targetEnemy.transform.position);
                        if (dist <= _stats.AttackRange)
                        {
                            PerformNormalAttack();
                        }
                        else
                        {
                            StartAttackingEnemy(_targetEnemy);
                        }
                    }
                    else
                    {
                        CancelAttack();
                    }
                }
            }
        }

        private void CancelAttack()
        {
            _targetEnemy = null;
            _isAttacking = false;
            _isApproachingEnemy = false;
            _agent.stoppingDistance = 0.2f;
        }

        #endregion

        #region Utility

        private void UpdateAnimations()
        {
            if (animator == null) return;

            animator.SetBool("IsMoving", _agent.velocity.magnitude > 0.1f && !_isJumping);
            animator.SetBool("IsAttacking", _isAttacking);
        }

        #endregion

        // Item pickup via collider trigger
        private void OnTriggerEnter(Collider other)
        {
            var itemWorld = other.GetComponent<ItemWorld>();
            if (itemWorld != null)
            {
                itemWorld.Collect();
            }
        }
    }
}
