using UnityEngine;
using ConquerOnline.Core;
using ConquerOnline.Data;

namespace ConquerOnline.Player
{
    /// <summary>
    /// Manages player attributes, level, experience, and stat calculations.
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        [Header("Class Data")]
        [SerializeField] private ClassData classData;

        [Header("Current Stats")]
        public int Level { get; private set; } = 1;
        public int CurrentHP { get; private set; }
        public int MaxHP { get; private set; }
        public int CurrentMP { get; private set; }
        public int MaxMP { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public float MoveSpeed { get; private set; }
        public float AttackRange { get; private set; }
        public float AttackSpeed { get; private set; }

        [Header("Experience")]
        public int CurrentXP { get; private set; } = 0;
        public int RequiredXP { get; private set; } = 100;

        // Buff modifiers
        private float _attackBuffMultiplier = 1f;
        private float _defenseBuffMultiplier = 1f;

        public ClassData ClassInfo => classData;
        public int BuffedAttack => Mathf.RoundToInt(Attack * _attackBuffMultiplier);
        public int BuffedDefense => Mathf.RoundToInt(Defense * _defenseBuffMultiplier);
        public bool IsDead => CurrentHP <= 0;

        public void Initialize(ClassData data)
        {
            classData = data;
            Level = 1;
            CurrentXP = 0;
            CalculateStats();
            CurrentHP = MaxHP;
            CurrentMP = MaxMP;
            NotifyUI();
        }

        private void CalculateStats()
        {
            MaxHP = classData.GetHPAtLevel(Level);
            MaxMP = classData.GetMPAtLevel(Level);
            Attack = classData.GetATKAtLevel(Level);
            Defense = classData.GetDEFAtLevel(Level);
            MoveSpeed = classData.baseMoveSpeed;
            AttackRange = classData.attackRange;
            AttackSpeed = classData.attackSpeed;
            RequiredXP = CalculateRequiredXP(Level);
        }

        private int CalculateRequiredXP(int level)
        {
            // Exponential growth curve
            return Mathf.RoundToInt(100 * Mathf.Pow(1.5f, level - 1));
        }

        /// <summary>
        /// Add experience points and check for level up.
        /// </summary>
        public void AddExperience(int xp)
        {
            CurrentXP += xp;

            while (CurrentXP >= RequiredXP)
            {
                CurrentXP -= RequiredXP;
                LevelUp();
            }

            GameEvents.OnExperienceChanged?.Invoke(CurrentXP, RequiredXP, Level);
        }

        private void LevelUp()
        {
            Level++;
            CalculateStats();

            // Restore HP and MP on level up
            CurrentHP = MaxHP;
            CurrentMP = MaxMP;

            GameEvents.OnLevelUp?.Invoke(Level);
            GameEvents.LogCombat($"Level Up! Voce atingiu o nivel {Level}.", Color.yellow);
            NotifyUI();
        }

        /// <summary>
        /// Take damage from an enemy or source.
        /// </summary>
        public void TakeDamage(int rawDamage, string sourceName = "")
        {
            int actualDamage = Mathf.Max(1, rawDamage - BuffedDefense);
            CurrentHP = Mathf.Max(0, CurrentHP - actualDamage);

            GameEvents.OnHealthChanged?.Invoke(CurrentHP, MaxHP);
            GameEvents.OnDamageReceived?.Invoke(sourceName, actualDamage);
            GameEvents.OnPlayerDamaged?.Invoke(actualDamage);

            if (!string.IsNullOrEmpty(sourceName))
            {
                GameEvents.LogCombat($"{sourceName} causou {actualDamage} de dano em voce.", Color.red);
            }

            if (IsDead)
            {
                Die();
            }
        }

        /// <summary>
        /// Heal the player by a flat amount.
        /// </summary>
        public void Heal(int amount)
        {
            CurrentHP = Mathf.Min(MaxHP, CurrentHP + amount);
            GameEvents.OnHealthChanged?.Invoke(CurrentHP, MaxHP);
            GameEvents.LogCombat($"Voce recuperou {amount} de vida.", Color.green);
        }

        /// <summary>
        /// Restore mana by a flat amount.
        /// </summary>
        public void RestoreMana(int amount)
        {
            CurrentMP = Mathf.Min(MaxMP, CurrentMP + amount);
            GameEvents.OnManaChanged?.Invoke(CurrentMP, MaxMP);
        }

        /// <summary>
        /// Consume mana for skill usage. Returns true if successful.
        /// </summary>
        public bool ConsumeMana(int amount)
        {
            if (CurrentMP < amount)
                return false;

            CurrentMP -= amount;
            GameEvents.OnManaChanged?.Invoke(CurrentMP, MaxMP);
            return true;
        }

        /// <summary>
        /// Apply attack buff multiplier for a duration.
        /// </summary>
        public void ApplyAttackBuff(float multiplier, float duration)
        {
            StartCoroutine(AttackBuffCoroutine(multiplier, duration));
        }

        private System.Collections.IEnumerator AttackBuffCoroutine(float multiplier, float duration)
        {
            _attackBuffMultiplier = multiplier;
            yield return new WaitForSeconds(duration);
            _attackBuffMultiplier = 1f;
        }

        /// <summary>
        /// Apply defense buff multiplier for a duration.
        /// </summary>
        public void ApplyDefenseBuff(float multiplier, float duration)
        {
            StartCoroutine(DefenseBuffCoroutine(multiplier, duration));
        }

        private System.Collections.IEnumerator DefenseBuffCoroutine(float multiplier, float duration)
        {
            _defenseBuffMultiplier = multiplier;
            yield return new WaitForSeconds(duration);
            _defenseBuffMultiplier = 1f;
        }

        private void Die()
        {
            GameEvents.LogCombat("Voce morreu!", Color.red);
            // Respawn logic - restore HP and teleport to spawn
            StartCoroutine(RespawnCoroutine());
        }

        private System.Collections.IEnumerator RespawnCoroutine()
        {
            yield return new WaitForSeconds(3f);
            CurrentHP = MaxHP;
            CurrentMP = MaxMP;
            transform.position = Vector3.zero; // Spawn point
            NotifyUI();
            GameEvents.LogCombat("Voce renasceu na cidade.", Color.cyan);
        }

        private void NotifyUI()
        {
            GameEvents.OnHealthChanged?.Invoke(CurrentHP, MaxHP);
            GameEvents.OnManaChanged?.Invoke(CurrentMP, MaxMP);
            GameEvents.OnExperienceChanged?.Invoke(CurrentXP, RequiredXP, Level);
        }
    }
}
