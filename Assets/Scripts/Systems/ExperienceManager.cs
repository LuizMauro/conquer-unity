using UnityEngine;
using ConquerOnline.Core;

namespace ConquerOnline.Systems
{
    /// <summary>
    /// Manages experience curves and level-up effects.
    /// Works in conjunction with PlayerStats.
    /// </summary>
    public class ExperienceManager : MonoBehaviour
    {
        [Header("Level Up Effect")]
        [SerializeField] private GameObject levelUpEffectPrefab;

        private void OnEnable()
        {
            GameEvents.OnLevelUp += HandleLevelUp;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelUp -= HandleLevelUp;
        }

        private void HandleLevelUp(int newLevel)
        {
            // Spawn level up effect on player
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && levelUpEffectPrefab != null)
            {
                var effect = Instantiate(levelUpEffectPrefab, player.transform.position, Quaternion.identity);
                Destroy(effect, 3f);
            }

            // Play level up sound (AudioManager would handle this)
            Debug.Log($"[ExperienceManager] Player reached level {newLevel}!");
        }
    }
}
