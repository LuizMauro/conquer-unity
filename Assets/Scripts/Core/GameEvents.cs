using UnityEngine;

namespace ConquerOnline.Core
{
    /// <summary>
    /// Central event system for decoupled communication between game systems.
    /// </summary>
    public static class GameEvents
    {
        // Player Events
        public static System.Action<int, int> OnHealthChanged;          // currentHP, maxHP
        public static System.Action<int, int> OnManaChanged;            // currentMP, maxMP
        public static System.Action<int, int, int> OnExperienceChanged; // currentXP, requiredXP, level
        public static System.Action<int> OnLevelUp;                     // newLevel
        public static System.Action<float> OnPlayerDamaged;             // damageAmount

        // Combat Events
        public static System.Action<string, int> OnDamageDealt;         // targetName, damage
        public static System.Action<string, int> OnDamageReceived;      // sourceName, damage
        public static System.Action<string> OnEnemyKilled;              // enemyName
        public static System.Action<string, int> OnSkillHit;            // skillName, enemyCount

        // Skill Events
        public static System.Action<int> OnSkillSelected;               // skillSlotIndex
        public static System.Action<int> OnSkillExecuted;               // skillSlotIndex
        public static System.Action<int, float> OnSkillCooldownUpdate;  // skillSlotIndex, remainingTime

        // Item Events
        public static System.Action<string, int> OnItemCollected;       // itemName, quantity
        public static System.Action<string> OnItemUsed;                 // itemName
        public static System.Action<int> OnSilverChanged;               // totalSilver

        // Inventory Events
        public static System.Action<int> OnHealthPotionChanged;         // quantity
        public static System.Action<int> OnManaPotionChanged;           // quantity

        // Log Events
        public static System.Action<string, Color> OnCombatLog;         // message, color

        /// <summary>
        /// Logs a combat message with default white color.
        /// </summary>
        public static void LogCombat(string message)
        {
            OnCombatLog?.Invoke(message, Color.white);
        }

        /// <summary>
        /// Logs a combat message with specified color.
        /// </summary>
        public static void LogCombat(string message, Color color)
        {
            OnCombatLog?.Invoke(message, color);
        }
    }
}
