using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using ConquerOnline.Core;

namespace ConquerOnline.UI
{
    /// <summary>
    /// Menu scene UI controller with class selection and game start.
    /// Creates the entire menu UI programmatically.
    /// </summary>
    public class MenuUI : MonoBehaviour
    {
        [Header("Class Data References")]
        [SerializeField] private Data.ClassData[] availableClasses;

        private Canvas _canvas;
        private InputField _nameInput;
        private int _selectedClassIndex = 0;
        private Image[] _classCards;
        private Text _classDescription;

        private void Start()
        {
            CreateMenuUI();
        }

        private void CreateMenuUI()
        {
            // EventSystem (required for UI clicks)
            if (FindObjectOfType<EventSystem>() == null)
            {
                var eventSystemGO = new GameObject("EventSystem");
                eventSystemGO.AddComponent<EventSystem>();
                eventSystemGO.AddComponent<StandaloneInputModule>();
            }

            // Canvas
            _canvas = gameObject.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            gameObject.AddComponent<GraphicRaycaster>();

            // Background
            var bg = CreateUIElement("Background", transform);
            var bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            var bgImage = bg.AddComponent<Image>();
            bgImage.color = new Color(0.05f, 0.05f, 0.1f, 1f);

            // Title
            CreateText(transform, "CONQUER ONLINE 2.0", 48, new Color(1f, 0.84f, 0f),
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -60), new Vector2(600, 60));

            // Subtitle
            CreateText(transform, "MVP - Selecione sua Classe", 20, Color.white,
                new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -120), new Vector2(400, 30));

            // Class selection cards
            CreateClassCards();

            // Class description
            _classDescription = CreateText(transform, "", 16, Color.white,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, -80), new Vector2(500, 60));
            _classDescription.alignment = TextAnchor.MiddleCenter;

            // Name input
            CreateNameInput();

            // Start button
            CreateStartButton();

            // Select first class by default
            SelectClass(0);
        }

        private void CreateClassCards()
        {
            if (availableClasses == null || availableClasses.Length == 0) return;

            _classCards = new Image[availableClasses.Length];
            float cardWidth = 180f;
            float spacing = 20f;
            float totalWidth = (cardWidth + spacing) * availableClasses.Length - spacing;
            float startX = -totalWidth / 2f + cardWidth / 2f;

            for (int i = 0; i < availableClasses.Length; i++)
            {
                var classData = availableClasses[i];
                float xPos = startX + i * (cardWidth + spacing);

                var card = CreateUIElement($"ClassCard_{classData.className}", transform);
                var cardRect = card.GetComponent<RectTransform>();
                cardRect.anchorMin = new Vector2(0.5f, 0.5f);
                cardRect.anchorMax = new Vector2(0.5f, 0.5f);
                cardRect.pivot = new Vector2(0.5f, 0.5f);
                cardRect.anchoredPosition = new Vector2(xPos, 50);
                cardRect.sizeDelta = new Vector2(cardWidth, 220);

                var cardImage = card.AddComponent<Image>();
                cardImage.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);
                _classCards[i] = cardImage;

                // Class name
                CreateText(card.transform, classData.className, 18, classData.classColor,
                    new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                    new Vector2(0, -15), new Vector2(160, 25));

                // Stats
                string stats = $"HP: {classData.baseHP}\nATK: {classData.baseATK}\nDEF: {classData.baseDEF}";
                CreateText(card.transform, stats, 14, Color.gray,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(0, -10), new Vector2(140, 80));

                // Button
                var btn = card.AddComponent<Button>();
                int index = i; // Capture for closure
                btn.onClick.AddListener(() => SelectClass(index));

                // Color block
                var colors = btn.colors;
                colors.normalColor = new Color(0.15f, 0.15f, 0.2f, 0.9f);
                colors.highlightedColor = new Color(0.25f, 0.25f, 0.35f, 1f);
                colors.pressedColor = new Color(0.1f, 0.1f, 0.15f, 1f);
                btn.colors = colors;
            }
        }

        private void CreateNameInput()
        {
            var inputGO = CreateUIElement("NameInput", transform);
            var inputRect = inputGO.GetComponent<RectTransform>();
            inputRect.anchorMin = new Vector2(0.5f, 0.5f);
            inputRect.anchorMax = new Vector2(0.5f, 0.5f);
            inputRect.pivot = new Vector2(0.5f, 0.5f);
            inputRect.anchoredPosition = new Vector2(0, -150);
            inputRect.sizeDelta = new Vector2(300, 40);

            var inputImage = inputGO.AddComponent<Image>();
            inputImage.color = new Color(0.2f, 0.2f, 0.25f, 1f);

            _nameInput = inputGO.AddComponent<InputField>();
            _nameInput.characterLimit = 16;

            // Placeholder
            var placeholder = CreateText(inputGO.transform, "Digite seu nome...", 16, Color.gray,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var phRect = placeholder.GetComponent<RectTransform>();
            phRect.anchorMin = Vector2.zero;
            phRect.anchorMax = Vector2.one;
            phRect.offsetMin = new Vector2(10, 0);
            phRect.offsetMax = new Vector2(-10, 0);
            placeholder.alignment = TextAnchor.MiddleLeft;
            _nameInput.placeholder = placeholder;

            // Text component
            var inputText = CreateText(inputGO.transform, "", 16, Color.white,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var itRect = inputText.GetComponent<RectTransform>();
            itRect.anchorMin = Vector2.zero;
            itRect.anchorMax = Vector2.one;
            itRect.offsetMin = new Vector2(10, 0);
            itRect.offsetMax = new Vector2(-10, 0);
            inputText.alignment = TextAnchor.MiddleLeft;
            _nameInput.textComponent = inputText;
        }

        private void CreateStartButton()
        {
            var btnGO = CreateUIElement("StartButton", transform);
            var btnRect = btnGO.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0.5f);
            btnRect.anchorMax = new Vector2(0.5f, 0.5f);
            btnRect.pivot = new Vector2(0.5f, 0.5f);
            btnRect.anchoredPosition = new Vector2(0, -210);
            btnRect.sizeDelta = new Vector2(250, 50);

            var btnImage = btnGO.AddComponent<Image>();
            btnImage.color = new Color(0.8f, 0.6f, 0.1f, 1f);

            var btn = btnGO.AddComponent<Button>();
            btn.onClick.AddListener(OnStartGame);

            var colors = btn.colors;
            colors.normalColor = new Color(0.8f, 0.6f, 0.1f, 1f);
            colors.highlightedColor = new Color(1f, 0.8f, 0.2f, 1f);
            colors.pressedColor = new Color(0.6f, 0.4f, 0.05f, 1f);
            btn.colors = colors;

            CreateText(btnGO.transform, "ENTRAR NO MUNDO", 20, Color.white,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        }

        private void SelectClass(int index)
        {
            _selectedClassIndex = index;

            // Update card visuals
            for (int i = 0; i < _classCards.Length; i++)
            {
                if (_classCards[i] != null)
                {
                    _classCards[i].color = i == index
                        ? new Color(0.3f, 0.25f, 0.1f, 1f)
                        : new Color(0.15f, 0.15f, 0.2f, 0.9f);
                }
            }

            // Update description
            if (availableClasses != null && index < availableClasses.Length)
            {
                var data = availableClasses[index];
                if (_classDescription != null)
                    _classDescription.text = data.description;
            }
        }

        private void OnStartGame()
        {
            string playerName = _nameInput != null && !string.IsNullOrEmpty(_nameInput.text)
                ? _nameInput.text : "Hero";

            GameManager.Instance.StartGame(playerName, _selectedClassIndex);
        }

        #region UI Helpers

        private GameObject CreateUIElement(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            return go;
        }

        private Text CreateText(Transform parent, string content, int fontSize, Color color,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 position, Vector2 size)
        {
            var go = new GameObject("Text");
            go.transform.SetParent(parent, false);

            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            if (size != Vector2.zero)
                rect.sizeDelta = size;

            var text = go.AddComponent<Text>();
            text.text = content;
            text.fontSize = fontSize;
            text.color = color;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;

            return text;
        }

        #endregion
    }
}
