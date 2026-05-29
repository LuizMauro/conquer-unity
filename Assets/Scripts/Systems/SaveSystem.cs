using UnityEngine;
using ConquerOnline.Core;
using ConquerOnline.Player;
using ConquerOnline.Items;

namespace ConquerOnline.Systems
{
    /// <summary>
    /// Handles saving and loading game state using JSON serialization.
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        private const string SAVE_KEY = "ConquerOnline_SaveData";

        [System.Serializable]
        private class SaveData
        {
            public string playerName;
            public int classIndex;
            public int level;
            public int currentXP;
            public int currentHP;
            public int currentMP;
            public int healthPotions;
            public int manaPotions;
            public int silver;
            public float posX;
            public float posY;
            public float gameTime;
        }

        private void OnEnable()
        {
            GameEvents.OnLevelUp += AutoSaveOnLevelUp;
        }

        private void OnDisable()
        {
            GameEvents.OnLevelUp -= AutoSaveOnLevelUp;
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause) Save();
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        private void AutoSaveOnLevelUp(int level)
        {
            Save();
            GameEvents.LogCombat("Jogo salvo automaticamente.", Color.gray);
        }

        /// <summary>
        /// Save current game state.
        /// </summary>
        public void Save()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;

            var stats = player.GetComponent<PlayerStats>();
            if (stats == null) return;

            var inventory = InventoryManager.Instance;

            SaveData data = new SaveData
            {
                playerName = GameManager.Instance?.PlayerName ?? "Hero",
                classIndex = GameManager.Instance?.SelectedClassIndex ?? 0,
                level = stats.Level,
                currentXP = stats.CurrentXP,
                currentHP = stats.CurrentHP,
                currentMP = stats.CurrentMP,
                healthPotions = inventory?.HealthPotions ?? 0,
                manaPotions = inventory?.ManaPotions ?? 0,
                silver = inventory?.Silver ?? 0,
                posX = player.transform.position.x,
                posY = player.transform.position.y,
                gameTime = GameManager.Instance?.GameTime ?? 0f
            };

            string json = JsonUtility.ToJson(data);
            PlayerPrefs.SetString(SAVE_KEY, json);
            PlayerPrefs.Save();

            Debug.Log("[SaveSystem] Game saved successfully.");
        }

        /// <summary>
        /// Load saved game state. Returns true if save data exists.
        /// </summary>
        public bool Load()
        {
            if (!PlayerPrefs.HasKey(SAVE_KEY))
                return false;

            string json = PlayerPrefs.GetString(SAVE_KEY);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            if (data == null) return false;

            // Apply loaded data
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayerName = data.playerName;
                GameManager.Instance.SelectedClassIndex = data.classIndex;
            }

            Debug.Log($"[SaveSystem] Game loaded: {data.playerName} Lv.{data.level}");
            return true;
        }

        /// <summary>
        /// Check if a save file exists.
        /// </summary>
        public static bool HasSaveData()
        {
            return PlayerPrefs.HasKey(SAVE_KEY);
        }

        /// <summary>
        /// Delete save data.
        /// </summary>
        public static void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SAVE_KEY);
            PlayerPrefs.Save();
        }
    }
}
