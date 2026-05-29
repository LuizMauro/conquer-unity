using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

namespace ConquerOnline.Systems
{
    /// <summary>
    /// Boot scene loader that shows a loading screen and transitions to the menu.
    /// </summary>
    public class BootLoader : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float minimumLoadTime = 2f;
        [SerializeField] private string nextScene = "MenuScene";

        private void Start()
        {
            StartCoroutine(LoadSequence());
        }

        private IEnumerator LoadSequence()
        {
            // Create simple loading UI
            CreateLoadingUI();

            float timer = 0f;

            // Simulate loading / initialize systems
            while (timer < minimumLoadTime)
            {
                timer += Time.deltaTime;
                yield return null;
            }

            // Ensure GameManager exists
            var _ = Core.GameManager.Instance;

            // Load menu scene
            SceneManager.LoadScene(nextScene);
        }

        private void CreateLoadingUI()
        {
            // Create canvas
            var canvasGO = new GameObject("LoadingCanvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGO.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            // Background
            var bg = new GameObject("Background");
            bg.transform.SetParent(canvasGO.transform, false);
            var bgRect = bg.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            var bgImage = bg.AddComponent<UnityEngine.UI.Image>();
            bgImage.color = Color.black;

            // Title
            var titleGO = new GameObject("Title");
            titleGO.transform.SetParent(canvasGO.transform, false);
            var titleRect = titleGO.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 0.6f);
            titleRect.anchorMax = new Vector2(0.5f, 0.6f);
            titleRect.sizeDelta = new Vector2(600, 60);
            var titleText = titleGO.AddComponent<UnityEngine.UI.Text>();
            titleText.text = "CONQUER ONLINE 2.0";
            titleText.fontSize = 48;
            titleText.color = new Color(1f, 0.84f, 0f);
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            // Loading text
            var loadGO = new GameObject("Loading");
            loadGO.transform.SetParent(canvasGO.transform, false);
            var loadRect = loadGO.AddComponent<RectTransform>();
            loadRect.anchorMin = new Vector2(0.5f, 0.4f);
            loadRect.anchorMax = new Vector2(0.5f, 0.4f);
            loadRect.sizeDelta = new Vector2(300, 30);
            var loadText = loadGO.AddComponent<UnityEngine.UI.Text>();
            loadText.text = "Carregando...";
            loadText.fontSize = 20;
            loadText.color = Color.white;
            loadText.alignment = TextAnchor.MiddleCenter;
            loadText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
    }
}
