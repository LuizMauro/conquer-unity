using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace ConquerOnline.UI
{
    /// <summary>
    /// Programmatically creates the entire HUD at runtime.
    /// This allows the MVP to run without pre-built UI prefabs.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        private Canvas _canvas;
        private Slider _hpSlider;
        private Slider _mpSlider;
        private Slider _xpSlider;
        private Text _hpText;
        private Text _mpText;
        private Text _xpText;
        private Text _levelText;
        private Text _hpPotionText;
        private Text _mpPotionText;
        private Text _silverText;
        private Text _activeSkillText;
        private Image _activeSkillBackground;
        private GameObject _activeSkillContainer;
        private Player.SkillManager _playerSkillManager;
        private float _pulseTimer;

        private void Awake()
        {
            CreateHUD();
        }

        private void OnEnable()
        {
            Core.GameEvents.OnHealthChanged += UpdateHP;
            Core.GameEvents.OnManaChanged += UpdateMP;
            Core.GameEvents.OnExperienceChanged += UpdateXP;
            Core.GameEvents.OnLevelUp += UpdateLevel;
            Core.GameEvents.OnHealthPotionChanged += UpdateHPPotions;
            Core.GameEvents.OnManaPotionChanged += UpdateMPPotions;
            Core.GameEvents.OnSilverChanged += UpdateSilver;
            Core.GameEvents.OnSkillSelected += UpdateActiveSkill;
        }

        private void OnDisable()
        {
            Core.GameEvents.OnHealthChanged -= UpdateHP;
            Core.GameEvents.OnManaChanged -= UpdateMP;
            Core.GameEvents.OnExperienceChanged -= UpdateXP;
            Core.GameEvents.OnLevelUp -= UpdateLevel;
            Core.GameEvents.OnHealthPotionChanged -= UpdateHPPotions;
            Core.GameEvents.OnManaPotionChanged -= UpdateMPPotions;
            Core.GameEvents.OnSilverChanged -= UpdateSilver;
            Core.GameEvents.OnSkillSelected -= UpdateActiveSkill;
        }

        private void CreateHUD()
        {
            // EventSystem (required for UI interaction)
            if (FindObjectOfType<EventSystem>() == null)
            {
                var eventSystemGO = new GameObject("EventSystem");
                eventSystemGO.AddComponent<EventSystem>();
                eventSystemGO.AddComponent<StandaloneInputModule>();
            }

            // Create Canvas
            _canvas = gameObject.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 100;

            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            gameObject.AddComponent<GraphicRaycaster>();

            // === TOP LEFT: HP, MP, XP, Level ===
            CreateStatusBars();

            // === BOTTOM CENTER: Skill hints ===
            CreateSkillHints();

            // === TOP RIGHT: Potions and Silver ===
            CreateItemDisplay();

            // === CENTER BOTTOM: Active Skill Indicator ===
            CreateActiveSkillIndicator();
        }

        private void CreateStatusBars()
        {
            // Container
            var container = CreateUIElement("StatusBars", transform);
            var rect = container.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(20, -20);
            rect.sizeDelta = new Vector2(300, 120);

            // Level text
            _levelText = CreateText(container.transform, "LV. 1", 24, Color.yellow,
                new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 1), new Vector2(10, -5), new Vector2(100, 30));

            // HP Bar
            _hpSlider = CreateBar(container.transform, "HP", Color.red, new Vector2(10, -35), out _hpText);

            // MP Bar
            _mpSlider = CreateBar(container.transform, "MP", Color.blue, new Vector2(10, -60), out _mpText);

            // XP Bar
            _xpSlider = CreateBar(container.transform, "XP", new Color(1f, 0.84f, 0f), new Vector2(10, -85), out _xpText);
        }

        private Slider CreateBar(Transform parent, string label, Color fillColor, Vector2 position, out Text valueText)
        {
            var barGO = CreateUIElement($"{label}Bar", parent);
            var barRect = barGO.GetComponent<RectTransform>();
            barRect.anchorMin = new Vector2(0, 1);
            barRect.anchorMax = new Vector2(0, 1);
            barRect.pivot = new Vector2(0, 1);
            barRect.anchoredPosition = position;
            barRect.sizeDelta = new Vector2(250, 20);

            // Background
            var bgImage = barGO.AddComponent<Image>();
            bgImage.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

            // Slider
            var slider = barGO.AddComponent<Slider>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 1f;
            slider.interactable = false;

            // Fill area
            var fillArea = CreateUIElement("FillArea", barGO.transform);
            var fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = new Vector2(2, 2);
            fillAreaRect.offsetMax = new Vector2(-2, -2);

            var fill = CreateUIElement("Fill", fillArea.transform);
            var fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;

            var fillImage = fill.AddComponent<Image>();
            fillImage.color = fillColor;

            slider.fillRect = fillRect;

            // Value text
            valueText = CreateText(barGO.transform, "100/100", 12, Color.white,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var vtRect = valueText.GetComponent<RectTransform>();
            vtRect.anchorMin = Vector2.zero;
            vtRect.anchorMax = Vector2.one;
            vtRect.offsetMin = Vector2.zero;
            vtRect.offsetMax = Vector2.zero;
            valueText.alignment = TextAnchor.MiddleCenter;

            return slider;
        }

        private void CreateSkillHints()
        {
            var container = CreateUIElement("SkillHints", transform);
            var rect = container.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0);
            rect.anchorMax = new Vector2(0.5f, 0);
            rect.pivot = new Vector2(0.5f, 0);
            rect.anchoredPosition = new Vector2(0, 20);
            rect.sizeDelta = new Vector2(400, 40);

            var text = CreateText(container.transform, "[1][2][3] Selecionar Habilidade | Botao Direito: Executar | Q: HP Potion | E: MP Potion",
                12, Color.white, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var tRect = text.GetComponent<RectTransform>();
            tRect.anchorMin = Vector2.zero;
            tRect.anchorMax = Vector2.one;
            tRect.offsetMin = Vector2.zero;
            tRect.offsetMax = Vector2.zero;
            text.alignment = TextAnchor.MiddleCenter;
        }

        private void CreateItemDisplay()
        {
            var container = CreateUIElement("ItemDisplay", transform);
            var rect = container.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(1, 1);
            rect.anchoredPosition = new Vector2(-20, -20);
            rect.sizeDelta = new Vector2(200, 80);

            _hpPotionText = CreateText(container.transform, "HP Potion: x3", 14, Color.green,
                new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-10, -10), new Vector2(180, 20));
            _hpPotionText.alignment = TextAnchor.MiddleRight;

            _mpPotionText = CreateText(container.transform, "MP Potion: x3", 14, new Color(0.3f, 0.6f, 1f),
                new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-10, -35), new Vector2(180, 20));
            _mpPotionText.alignment = TextAnchor.MiddleRight;

            _silverText = CreateText(container.transform, "Silver: 0", 14, Color.white,
                new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-10, -60), new Vector2(180, 20));
            _silverText.alignment = TextAnchor.MiddleRight;
        }

        private void CreateActiveSkillIndicator()
        {
            // Container above skill hints, centered at bottom
            _activeSkillContainer = CreateUIElement("ActiveSkillIndicator", transform);
            var rect = _activeSkillContainer.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0);
            rect.anchorMax = new Vector2(0.5f, 0);
            rect.pivot = new Vector2(0.5f, 0);
            rect.anchoredPosition = new Vector2(0, 70);
            rect.sizeDelta = new Vector2(400, 60);

            // Background panel
            _activeSkillBackground = _activeSkillContainer.AddComponent<Image>();
            _activeSkillBackground.color = new Color(1f, 0.84f, 0f, 0.85f); // Gold

            // Outline
            var outline = _activeSkillContainer.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(2, -2);

            // Text
            _activeSkillText = CreateText(_activeSkillContainer.transform,
                "[Nenhuma habilidade selecionada]", 22, Color.white,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var txtRect = _activeSkillText.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.offsetMin = new Vector2(10, 0);
            txtRect.offsetMax = new Vector2(-10, 0);
            _activeSkillText.alignment = TextAnchor.MiddleCenter;
            _activeSkillText.fontStyle = FontStyle.Bold;

            // Add text outline
            var textOutline = _activeSkillText.gameObject.AddComponent<Outline>();
            textOutline.effectColor = Color.black;
            textOutline.effectDistance = new Vector2(1, -1);

            // Hide initially
            _activeSkillContainer.SetActive(false);
        }

        private void Update()
        {
            // Pulse animation for active skill indicator
            if (_activeSkillContainer != null && _activeSkillContainer.activeSelf)
            {
                _pulseTimer += Time.deltaTime;
                float scale = 1f + Mathf.Sin(_pulseTimer * 4f) * 0.04f;
                _activeSkillContainer.transform.localScale = Vector3.one * scale;
            }
        }

        #region Update Methods

        private void UpdateHP(int current, int max)
        {
            if (_hpSlider != null) _hpSlider.value = (float)current / max;
            if (_hpText != null) _hpText.text = $"{current}/{max}";
        }

        private void UpdateMP(int current, int max)
        {
            if (_mpSlider != null) _mpSlider.value = (float)current / max;
            if (_mpText != null) _mpText.text = $"{current}/{max}";
        }

        private void UpdateXP(int current, int required, int level)
        {
            if (_xpSlider != null) _xpSlider.value = (float)current / required;
            if (_xpText != null) _xpText.text = $"{current}/{required}";
        }

        private void UpdateLevel(int level)
        {
            if (_levelText != null) _levelText.text = $"LV. {level}";
        }

        private void UpdateHPPotions(int count)
        {
            if (_hpPotionText != null) _hpPotionText.text = $"HP Potion [Q]: x{count}";
        }

        private void UpdateMPPotions(int count)
        {
            if (_mpPotionText != null) _mpPotionText.text = $"MP Potion [E]: x{count}";
        }

        private void UpdateSilver(int amount)
        {
            if (_silverText != null) _silverText.text = $"Silver: {amount}";
        }

        private void UpdateActiveSkill(int skillIndex)
        {
            if (_activeSkillContainer == null) return;

            // Find player's skill manager if not cached
            if (_playerSkillManager == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    _playerSkillManager = player.GetComponent<Player.SkillManager>();
            }

            if (skillIndex < 0)
            {
                // No skill selected - hide indicator
                _activeSkillContainer.SetActive(false);
                return;
            }

            // Get skill info
            var skill = _playerSkillManager?.GetSkillAt(skillIndex);
            if (skill == null)
            {
                _activeSkillContainer.SetActive(false);
                return;
            }

            // Show indicator with skill name
            _activeSkillContainer.SetActive(true);
            _activeSkillText.text = $"► {skill.skillName.ToUpper()} ATIVO ◄  [Botao Direito p/ usar]";

            // Color background with skill color
            if (_activeSkillBackground != null)
            {
                Color bgColor = skill.skillColor;
                bgColor.a = 0.85f;
                _activeSkillBackground.color = bgColor;
            }

            _pulseTimer = 0f;
        }

        #endregion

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
            text.horizontalOverflow = HorizontalWrapMode.Overflow;

            return text;
        }

        #endregion
    }
}
