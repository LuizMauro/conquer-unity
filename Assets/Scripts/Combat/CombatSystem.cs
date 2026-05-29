using UnityEngine;
using System.Collections.Generic;

namespace ConquerOnline.Combat
{
    /// <summary>
    /// Static utility class for combat calculations and target detection.
    /// 3D version using Physics.OverlapSphere and Physics.BoxCast.
    /// </summary>
    public static class CombatSystem
    {
        /// <summary>
        /// Get all Damageable enemies within a radius of a position.
        /// </summary>
        public static List<Damageable> GetEnemiesInRadius(Vector3 center, float radius)
        {
            List<Damageable> enemies = new List<Damageable>();
            Collider[] colliders = Physics.OverlapSphere(center, radius);

            foreach (var col in colliders)
            {
                var damageable = col.GetComponent<Damageable>();
                if (damageable != null && !damageable.IsDead && damageable.IsEnemy)
                {
                    enemies.Add(damageable);
                }
            }

            return enemies;
        }

        /// <summary>
        /// Get all Damageable enemies in a line (for piercing attacks).
        /// </summary>
        public static List<Damageable> GetEnemiesInLine(Vector3 origin, Vector3 direction, float distance, float width = 0.5f)
        {
            List<Damageable> enemies = new List<Damageable>();
            RaycastHit[] hits = Physics.BoxCastAll(origin, new Vector3(width, width, width) * 0.5f, direction, Quaternion.identity, distance);

            foreach (var hit in hits)
            {
                var damageable = hit.collider.GetComponent<Damageable>();
                if (damageable != null && !damageable.IsDead && damageable.IsEnemy)
                {
                    if (!enemies.Contains(damageable))
                        enemies.Add(damageable);
                }
            }

            return enemies;
        }

        /// <summary>
        /// Calculate final damage considering attacker's ATK and target's DEF.
        /// </summary>
        public static int CalculateDamage(int attackerATK, int targetDEF)
        {
            float baseDamage = attackerATK - (targetDEF * 0.5f);
            float randomFactor = Random.Range(0.85f, 1.15f);
            int finalDamage = Mathf.Max(1, Mathf.RoundToInt(baseDamage * randomFactor));
            return finalDamage;
        }

        /// <summary>
        /// Check if a critical hit occurs (10% base chance).
        /// </summary>
        public static bool IsCriticalHit(float critChance = 0.1f)
        {
            return Random.value <= critChance;
        }
    }
}
