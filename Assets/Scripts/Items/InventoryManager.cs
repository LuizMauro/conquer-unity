using UnityEngine;
using ConquerOnline.Core;
using ConquerOnline.Player;

namespace ConquerOnline.Items
{
    /// <summary>
    /// Manages player inventory: potions, silver, and item usage.
    /// </summary>
    public class InventoryManager : Singleton<InventoryManager>
    {
        [Header("Inventory")]
        public int HealthPotions { get; private set; } = 3;
        public int ManaPotions { get; private set; } = 3;
        public int Silver { get; private set; } = 0;

        private PlayerStats _playerStats;

        protected override void Awake()
        {
            base.Awake();
        }

        private void Start()
        {
            // Notify UI of initial values
            GameEvents.OnHealthPotionChanged?.Invoke(HealthPotions);
            GameEvents.OnManaPotionChanged?.Invoke(ManaPotions);
            GameEvents.OnSilverChanged?.Invoke(Silver);
        }

        /// <summary>
        /// Set reference to player stats for potion usage.
        /// </summary>
        public void SetPlayerStats(PlayerStats stats)
        {
            _playerStats = stats;
        }

        public void AddHealthPotion(int amount)
        {
            HealthPotions += amount;
            GameEvents.OnHealthPotionChanged?.Invoke(HealthPotions);
        }

        public void AddManaPotion(int amount)
        {
            ManaPotions += amount;
            GameEvents.OnManaPotionChanged?.Invoke(ManaPotions);
        }

        public void AddSilver(int amount)
        {
            Silver += amount;
            GameEvents.OnSilverChanged?.Invoke(Silver);
        }

        /// <summary>
        /// Use a health potion (restores 30% of max HP).
        /// </summary>
        public void UseHealthPotion()
        {
            if (HealthPotions <= 0)
            {
                GameEvents.LogCombat("Sem pocoes de vida!", Color.red);
                return;
            }

            if (_playerStats == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    _playerStats = player.GetComponent<PlayerStats>();
            }

            if (_playerStats == null || _playerStats.IsDead) return;

            // Don't waste if at full HP
            if (_playerStats.CurrentHP >= _playerStats.MaxHP)
            {
                GameEvents.LogCombat("Vida ja esta cheia!", Color.gray);
                return;
            }

            HealthPotions--;
            int healAmount = Mathf.RoundToInt(_playerStats.MaxHP * 0.3f);
            _playerStats.Heal(healAmount);

            GameEvents.OnHealthPotionChanged?.Invoke(HealthPotions);
            GameEvents.OnItemUsed?.Invoke("Pocao de Vida");
        }

        /// <summary>
        /// Use a mana potion (restores 30% of max MP).
        /// </summary>
        public void UseManaPotion()
        {
            if (ManaPotions <= 0)
            {
                GameEvents.LogCombat("Sem pocoes de mana!", Color.blue);
                return;
            }

            if (_playerStats == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    _playerStats = player.GetComponent<PlayerStats>();
            }

            if (_playerStats == null || _playerStats.IsDead) return;

            if (_playerStats.CurrentMP >= _playerStats.MaxMP)
            {
                GameEvents.LogCombat("Mana ja esta cheia!", Color.gray);
                return;
            }

            ManaPotions--;
            int restoreAmount = Mathf.RoundToInt(_playerStats.MaxMP * 0.3f);
            _playerStats.RestoreMana(restoreAmount);

            GameEvents.OnManaPotionChanged?.Invoke(ManaPotions);
            GameEvents.OnItemUsed?.Invoke("Pocao de Mana");
            GameEvents.LogCombat($"Mana restaurada: +{restoreAmount} MP.", Color.blue);
        }
    }
}
