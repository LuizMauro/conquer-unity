using UnityEngine;

namespace ConquerOnline.Data
{
    /// <summary>
    /// ScriptableObject defining enemy properties and behavior.
    /// </summary>
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "Conquer Online/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Enemy Info")]
        public string enemyName;
        public Sprite icon;

        [Header("Attributes")]
        public int maxHP = 50;
        public int attack = 5;
        public int defense = 2;
        public float moveSpeed = 3f;
        public float attackRange = 1.5f;
        public float attackSpeed = 0.8f; // attacks per second

        [Header("Behavior")]
        public EnemyBehavior behavior = EnemyBehavior.Patrol;
        public float detectionRange = 8f;
        public float patrolRadius = 5f;
        public float chaseRange = 12f; // max distance before giving up chase

        [Header("Rewards")]
        public int experienceReward = 20;
        public DropEntry[] dropTable;

        [Header("Visual")]
        public Color spriteColor = Color.white;
        public GameObject prefab;
        public GameObject deathEffectPrefab;
    }

    public enum EnemyBehavior
    {
        Patrol,     // Walks around, attacks if player is near
        Aggressive, // Chases player on sight
        Stationary  // Stays in place, attacks if player is in range
    }

    [System.Serializable]
    public class DropEntry
    {
        public ItemData item;
        [Range(0f, 1f)]
        public float dropChance = 0.3f;
        public int minQuantity = 1;
        public int maxQuantity = 1;
    }
}
