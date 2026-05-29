using UnityEngine;

namespace ConquerOnline.Data
{
    /// <summary>
    /// ScriptableObject defining a skill with all its properties.
    /// </summary>
    [CreateAssetMenu(fileName = "NewSkillData", menuName = "Conquer Online/Skill Data")]
    public class SkillData : ScriptableObject
    {
        [Header("Skill Info")]
        public string skillName;
        [TextArea(2, 4)]
        public string description;
        public Sprite icon;

        [Header("Skill Mechanics")]
        public SkillType skillType = SkillType.Projectile;
        public SkillTargetType targetType = SkillTargetType.Enemy;
        public float cooldown = 5f;
        public int manaCost = 10;
        public float damageMultiplier = 1.0f; // multiplier of base ATK
        public float range = 6f;
        public float areaRadius = 3f; // for AoE skills
        public float duration = 0f; // for buffs

        [Header("Buff Properties")]
        public float attackBuffMultiplier = 1.5f; // for Superman-type buffs
        public float defenseBuffMultiplier = 1.0f;

        [Header("Unlock")]
        public int unlockLevel = 1;

        [Header("Visual")]
        public GameObject effectPrefab;
        public GameObject projectilePrefab;
        public Color skillColor = Color.white;

        [Header("Audio")]
        public AudioClip castSound;
        public AudioClip hitSound;
    }

    public enum SkillType
    {
        Projectile,      // Single target projectile
        MultiProjectile, // One projectile per enemy in range (Scatter)
        AreaOfEffect,    // Damage in area (Fire Meteor)
        SelfBuff,        // Buff on self (Superman)
        PiercingLine,    // Line attack that pierces (Piercing Arrow)
        Heal             // Healing skill
    }

    public enum SkillTargetType
    {
        Enemy,
        Self,
        Ground,
        AllEnemiesInRange
    }
}
