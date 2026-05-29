using UnityEngine;
using System.Collections.Generic;
using ConquerOnline.Core;
using ConquerOnline.Data;
using ConquerOnline.Combat;

namespace ConquerOnline.Player
{
    /// <summary>
    /// Manages skill selection, cooldowns, and execution.
    /// Skills are selected with number keys and executed with right-click.
    /// 3D version using Physics.OverlapSphere.
    /// </summary>
    public class SkillManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerStats playerStats;

        // Skill state
        private SkillData[] _equippedSkills;
        private float[] _cooldownTimers;
        private int _selectedSkillIndex = -1;

        public int SelectedSkillIndex => _selectedSkillIndex;
        public SkillData SelectedSkill => _selectedSkillIndex >= 0 && _selectedSkillIndex < _equippedSkills.Length
            ? _equippedSkills[_selectedSkillIndex] : null;

        private void Awake()
        {
            if (playerStats == null)
                playerStats = GetComponent<PlayerStats>();
        }

        /// <summary>
        /// Initialize skills from class data.
        /// </summary>
        public void InitializeSkills(ClassData classData)
        {
            Debug.Log($"[SkillManager] InitializeSkills chamado para classe: {classData.className}");

            if (classData.skills == null)
            {
                Debug.LogError($"[SkillManager] {classData.className} tem skills NULL!");
                _equippedSkills = new SkillData[0];
                _cooldownTimers = new float[0];
                _selectedSkillIndex = -1;
                return;
            }

            _equippedSkills = classData.skills;
            _cooldownTimers = new float[_equippedSkills.Length];
            _selectedSkillIndex = -1;

            Debug.Log($"[SkillManager] {_equippedSkills.Length} skills equipadas:");
            for (int i = 0; i < _equippedSkills.Length; i++)
            {
                if (_equippedSkills[i] != null)
                    Debug.Log($"  [{i}] {_equippedSkills[i].skillName} (cooldown: {_equippedSkills[i].cooldown}s, unlock lv: {_equippedSkills[i].unlockLevel})");
                else
                    Debug.LogWarning($"  [{i}] NULL - faltando referencia no ClassData");
            }
        }

        private void Update()
        {
            UpdateCooldowns();
        }

        private void UpdateCooldowns()
        {
            if (_cooldownTimers == null) return;

            for (int i = 0; i < _cooldownTimers.Length; i++)
            {
                if (_cooldownTimers[i] > 0f)
                {
                    _cooldownTimers[i] -= Time.deltaTime;
                    GameEvents.OnSkillCooldownUpdate?.Invoke(i, _cooldownTimers[i]);

                    if (_cooldownTimers[i] <= 0f)
                    {
                        _cooldownTimers[i] = 0f;
                    }
                }
            }
        }

        /// <summary>
        /// Select a skill by slot index (0-based).
        /// </summary>
        public void SelectSkill(int slotIndex)
        {
            Debug.Log($"[SkillManager] SelectSkill({slotIndex}) chamado. Total de skills equipadas: {(_equippedSkills != null ? _equippedSkills.Length : 0)}");

            if (_equippedSkills == null)
            {
                Debug.LogWarning("[SkillManager] _equippedSkills e NULL! InitializeSkills nao foi chamado.");
                return;
            }

            if (slotIndex >= _equippedSkills.Length)
            {
                Debug.LogWarning($"[SkillManager] slotIndex {slotIndex} fora do alcance (max: {_equippedSkills.Length - 1})");
                return;
            }

            var skill = _equippedSkills[slotIndex];
            if (skill == null)
            {
                Debug.LogWarning($"[SkillManager] Skill no slot {slotIndex} e NULL");
                return;
            }

            Debug.Log($"[SkillManager] Skill encontrada: {skill.skillName} (unlock level: {skill.unlockLevel}, player level: {playerStats.Level})");

            // Check if skill is unlocked
            if (skill.unlockLevel > playerStats.Level)
            {
                GameEvents.LogCombat($"{skill.skillName} desbloqueia no nivel {skill.unlockLevel}.", Color.gray);
                return;
            }

            // Toggle selection (deselect if same skill)
            if (_selectedSkillIndex == slotIndex)
            {
                Debug.Log($"[SkillManager] Desselecionando {skill.skillName}");
                _selectedSkillIndex = -1;
                GameEvents.OnSkillSelected?.Invoke(-1);
                return;
            }

            _selectedSkillIndex = slotIndex;
            Debug.Log($"[SkillManager] {skill.skillName} SELECIONADA (index {slotIndex})");
            GameEvents.OnSkillSelected?.Invoke(slotIndex);
            GameEvents.LogCombat($"{skill.skillName} selecionado.", Color.cyan);
        }

        /// <summary>
        /// Execute the currently selected skill.
        /// </summary>
        public void ExecuteSelectedSkill(Vector3 targetPosition, GameObject targetEnemy = null)
        {
            if (_selectedSkillIndex < 0 || _equippedSkills == null) return;

            var skill = _equippedSkills[_selectedSkillIndex];
            if (skill == null) return;

            // Check cooldown
            if (_cooldownTimers[_selectedSkillIndex] > 0f)
            {
                GameEvents.LogCombat($"{skill.skillName} em recarga ({_cooldownTimers[_selectedSkillIndex]:F1}s).", Color.gray);
                return;
            }

            // Check mana
            if (!playerStats.ConsumeMana(skill.manaCost))
            {
                GameEvents.LogCombat("Mana insuficiente!", Color.blue);
                return;
            }

            // Start cooldown
            _cooldownTimers[_selectedSkillIndex] = skill.cooldown;

            // Execute based on skill type
            ExecuteSkillByType(skill, targetPosition, targetEnemy);

            GameEvents.OnSkillExecuted?.Invoke(_selectedSkillIndex);
        }

        private void ExecuteSkillByType(SkillData skill, Vector3 targetPosition, GameObject targetEnemy)
        {
            switch (skill.skillType)
            {
                case SkillType.SelfBuff:
                    ExecuteSelfBuff(skill);
                    break;

                case SkillType.MultiProjectile:
                    ExecuteMultiProjectile(skill);
                    break;

                case SkillType.AreaOfEffect:
                    ExecuteAreaOfEffect(skill, targetPosition);
                    break;

                case SkillType.Projectile:
                    ExecuteProjectile(skill, targetPosition, targetEnemy);
                    break;

                case SkillType.PiercingLine:
                    ExecutePiercingLine(skill, targetPosition);
                    break;

                case SkillType.Heal:
                    ExecuteHeal(skill);
                    break;
            }
        }

        #region Skill Execution Methods

        private void ExecuteSelfBuff(SkillData skill)
        {
            playerStats.ApplyAttackBuff(skill.attackBuffMultiplier, skill.duration);

            if (skill.effectPrefab != null)
            {
                var effect = Instantiate(skill.effectPrefab, transform.position, Quaternion.identity, transform);
                Destroy(effect, skill.duration);
            }

            GameEvents.LogCombat($"{skill.skillName} ativado! ATK +{(skill.attackBuffMultiplier - 1f) * 100}% por {skill.duration}s.", Color.yellow);
        }

        private void ExecuteMultiProjectile(SkillData skill)
        {
            List<Damageable> enemies = CombatSystem.GetEnemiesInRadius(transform.position, skill.range);

            if (enemies.Count == 0)
            {
                GameEvents.LogCombat("Nenhum inimigo no alcance!", Color.gray);
                playerStats.RestoreMana(skill.manaCost);
                _cooldownTimers[_selectedSkillIndex] = 0f;
                return;
            }

            int hitCount = 0;
            Vector3 spawnPos = transform.position + Vector3.up;

            foreach (var enemy in enemies)
            {
                if (enemy == null || enemy.IsDead) continue;

                int damage = Mathf.RoundToInt(playerStats.BuffedAttack * skill.damageMultiplier);

                if (skill.projectilePrefab != null)
                {
                    var proj = Instantiate(skill.projectilePrefab, spawnPos, Quaternion.identity);
                    var projectile = proj.GetComponent<Projectile>();
                    if (projectile != null)
                    {
                        projectile.Initialize(enemy.transform, damage, gameObject);
                    }
                }
                else
                {
                    // Use factory to create arrow at runtime
                    ProjectileFactory.SpawnArrow(spawnPos, enemy.transform, damage, gameObject, skill.skillColor);
                }

                hitCount++;
            }

            if (hitCount > 0)
            {
                GameEvents.OnSkillHit?.Invoke(skill.skillName, hitCount);
                GameEvents.LogCombat($"{skill.skillName} atinge {hitCount} inimigos!", Color.green);
            }
        }

        private void ExecuteAreaOfEffect(SkillData skill, Vector3 targetPosition)
        {
            // Spawn meteor effect that falls and explodes
            if (skill.effectPrefab != null)
            {
                var effect = Instantiate(skill.effectPrefab, targetPosition, Quaternion.identity);
                Destroy(effect, 3f);
            }
            else
            {
                // Use factory to create meteor
                ProjectileFactory.SpawnMeteor(targetPosition, skill.skillColor);
            }

            // Apply damage after a short delay (when meteor lands)
            StartCoroutine(DelayedAreaDamage(skill, targetPosition, 0.6f));
        }

        private System.Collections.IEnumerator DelayedAreaDamage(SkillData skill, Vector3 targetPosition, float delay)
        {
            yield return new WaitForSeconds(delay);

            List<Damageable> enemies = CombatSystem.GetEnemiesInRadius(targetPosition, skill.areaRadius);
            int hitCount = 0;

            foreach (var enemy in enemies)
            {
                if (enemy == null || enemy.IsDead) continue;

                int damage = Mathf.RoundToInt(playerStats.BuffedAttack * skill.damageMultiplier);
                enemy.TakeDamage(damage, gameObject);
                hitCount++;
            }

            // Spawn explosion sphere visualization
            SpawnExplosion(targetPosition, skill.areaRadius, skill.skillColor);

            if (hitCount > 0)
            {
                GameEvents.OnSkillHit?.Invoke(skill.skillName, hitCount);
                GameEvents.LogCombat($"{skill.skillName} atinge {hitCount} inimigos!", Color.red);
            }
            else
            {
                GameEvents.LogCombat($"{skill.skillName} nao atingiu nenhum alvo.", Color.gray);
            }
        }

        private void SpawnExplosion(Vector3 position, float radius, Color color)
        {
            var explosion = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            explosion.name = "Explosion";
            explosion.transform.position = position;
            explosion.transform.localScale = Vector3.zero;

            var renderer = explosion.GetComponent<Renderer>();
            renderer.material.color = new Color(color.r, color.g, color.b, 0.6f);
            renderer.material.EnableKeyword("_EMISSION");
            renderer.material.SetColor("_EmissionColor", color);

            // Remove collider
            var col = explosion.GetComponent<Collider>();
            if (col != null) Destroy(col);

            explosion.AddComponent<ExplosionEffect>().Initialize(radius * 2f);
        }

        private void ExecuteProjectile(SkillData skill, Vector3 targetPosition, GameObject targetEnemy)
        {
            Vector3 spawnPos = transform.position + Vector3.up;
            int damage = Mathf.RoundToInt(playerStats.BuffedAttack * skill.damageMultiplier);

            if (skill.projectilePrefab != null)
            {
                var proj = Instantiate(skill.projectilePrefab, spawnPos, Quaternion.identity);
                var projectile = proj.GetComponent<Projectile>();
                if (projectile != null)
                {
                    if (targetEnemy != null)
                        projectile.Initialize(targetEnemy.transform, damage, gameObject);
                    else
                        projectile.InitializeDirection(targetPosition, damage, gameObject);
                }
            }
            else
            {
                // Use factory
                if (targetEnemy != null)
                    ProjectileFactory.SpawnArrow(spawnPos, targetEnemy.transform, damage, gameObject, skill.skillColor);
                else
                    ProjectileFactory.SpawnDirectional(spawnPos, targetPosition, damage, gameObject, skill.skillColor);
            }

            GameEvents.LogCombat($"{skill.skillName} disparado!", skill.skillColor);
        }

        private void ExecutePiercingLine(SkillData skill, Vector3 targetPosition)
        {
            Vector3 direction = (targetPosition - transform.position).normalized;
            direction.y = 0;
            Vector3 spawnPos = transform.position + Vector3.up;
            int damage = Mathf.RoundToInt(playerStats.BuffedAttack * skill.damageMultiplier);

            if (skill.projectilePrefab != null)
            {
                var proj = Instantiate(skill.projectilePrefab, spawnPos, Quaternion.identity);
                var projectile = proj.GetComponent<Projectile>();
                if (projectile != null)
                {
                    projectile.InitializePiercing(direction, damage, skill.range, gameObject);
                }
            }
            else
            {
                ProjectileFactory.SpawnPiercing(spawnPos, direction, damage, skill.range, gameObject, skill.skillColor);
            }

            GameEvents.LogCombat($"{skill.skillName} disparado!", skill.skillColor);
        }

        private void ExecuteHeal(SkillData skill)
        {
            int healAmount = Mathf.RoundToInt(playerStats.MaxHP * skill.damageMultiplier);
            playerStats.Heal(healAmount);

            if (skill.effectPrefab != null)
            {
                var effect = Instantiate(skill.effectPrefab, transform.position, Quaternion.identity, transform);
                Destroy(effect, 2f);
            }

            GameEvents.LogCombat($"{skill.skillName}: +{healAmount} HP!", Color.green);
        }

        #endregion

        public SkillData GetSkillAt(int index)
        {
            if (_equippedSkills == null || index >= _equippedSkills.Length) return null;
            return _equippedSkills[index];
        }

        public float GetCooldownRemaining(int index)
        {
            if (_cooldownTimers == null || index >= _cooldownTimers.Length) return 0f;
            return _cooldownTimers[index];
        }

        public int GetSkillCount()
        {
            return _equippedSkills?.Length ?? 0;
        }
    }
}
