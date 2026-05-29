using UnityEngine;

namespace ConquerOnline.Data
{
    /// <summary>
    /// ScriptableObject defining a player class with base attributes and skills.
    /// </summary>
    [CreateAssetMenu(fileName = "NewClassData", menuName = "Conquer Online/Class Data")]
    public class ClassData : ScriptableObject
    {
        [Header("Class Info")]
        public string className;
        [TextArea(2, 4)]
        public string description;
        public Sprite classIcon;
        public Color classColor = Color.white;

        [Header("Base Attributes (Level 1)")]
        public int baseHP = 100;
        public int baseMP = 50;
        public int baseATK = 10;
        public int baseDEF = 5;
        public float baseMoveSpeed = 5f;
        public float attackRange = 1.5f;
        public float attackSpeed = 1f; // attacks per second

        [Header("Attribute Growth Per Level")]
        public int hpPerLevel = 20;
        public int mpPerLevel = 10;
        public int atkPerLevel = 3;
        public int defPerLevel = 2;

        [Header("Skills")]
        public SkillData[] skills;

        [Header("Prefab")]
        public GameObject playerPrefab;

        [Header("Combat Type")]
        public CombatType combatType = CombatType.Melee;

        /// <summary>
        /// Calculate HP at a given level.
        /// </summary>
        public int GetHPAtLevel(int level)
        {
            return baseHP + (hpPerLevel * (level - 1));
        }

        /// <summary>
        /// Calculate MP at a given level.
        /// </summary>
        public int GetMPAtLevel(int level)
        {
            return baseMP + (mpPerLevel * (level - 1));
        }

        /// <summary>
        /// Calculate ATK at a given level.
        /// </summary>
        public int GetATKAtLevel(int level)
        {
            return baseATK + (atkPerLevel * (level - 1));
        }

        /// <summary>
        /// Calculate DEF at a given level.
        /// </summary>
        public int GetDEFAtLevel(int level)
        {
            return baseDEF + (defPerLevel * (level - 1));
        }
    }

    public enum CombatType
    {
        Melee,
        Ranged,
        Magic
    }
}
