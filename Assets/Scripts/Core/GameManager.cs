using UnityEngine;
using UnityEngine.SceneManagement;
using ConquerOnline.Systems;

namespace ConquerOnline.Core
{
    /// <summary>
    /// Central game manager that controls global state, scene transitions, and game flow.
    /// </summary>
    public class GameManager : Singleton<GameManager>
    {
        [Header("Game State")]
        public string PlayerName { get; set; } = "Hero";
        public int SelectedClassIndex { get; set; } = 0;
        public bool IsGamePaused { get; private set; } = false;
        public float GameTime { get; private set; } = 0f;

        [Header("Scene Names")]
        private const string BOOT_SCENE = "BootScene";
        private const string MENU_SCENE = "MenuScene";
        private const string GAME_SCENE = "GameScene";

        // Events
        public System.Action OnGamePaused;
        public System.Action OnGameResumed;
        public System.Action OnGameOver;

        protected override void Awake()
        {
            base.Awake();
        }

        private void Update()
        {
            if (!IsGamePaused)
            {
                GameTime += Time.deltaTime;
            }

            // Pause toggle
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void StartGame(string playerName, int classIndex)
        {
            PlayerName = playerName;
            SelectedClassIndex = classIndex;
            GameTime = 0f;
            SceneManager.LoadScene(GAME_SCENE);
        }

        public void LoadMenu()
        {
            Time.timeScale = 1f;
            IsGamePaused = false;
            SceneManager.LoadScene(MENU_SCENE);
        }

        public void TogglePause()
        {
            IsGamePaused = !IsGamePaused;
            Time.timeScale = IsGamePaused ? 0f : 1f;

            if (IsGamePaused)
                OnGamePaused?.Invoke();
            else
                OnGameResumed?.Invoke();
        }

        public void TriggerGameOver()
        {
            OnGameOver?.Invoke();
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
