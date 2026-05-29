using UnityEngine;
using UnityEngine.UI;
using ConquerOnline.Core;
using ConquerOnline.Player;
using ConquerOnline.Data;

namespace ConquerOnline.UI
{
    /// <summary>
    /// UI controller for the skill bar at the bottom of the screen.
    /// Shows skill icons, selection highlight, cooldown overlay, and hotkey labels.
    /// </summary>
    public class SkillBarUI : MonoBehaviour
    {
        [Header("Skill Slots")]
        [SerializeField] private SkillSlotUI[] skillSlots;

        [Header("Selection Highlight")]
        [SerializeField] private Color selectedColor = new Color(1f, 0.84f, 0f, 1f); // Gold
        [SerializeField] private Color normalColor = new Color(0.3f, 0.3f, 0.3f, 1f);

        private SkillManager _skillManager;
        private int _currentSelectedIndex = -1;

        private void OnEnable()
        {
            GameEvents.OnSkillSelected += OnSkillSelected;
            GameEvents.OnSkillCooldownUpdate += OnCooldownUpdate;
            GameEvents.OnSkillExecuted += OnSkillExecuted;
        }

        private void OnDisable()
        {
            GameEvents.OnSkillSelected -= OnSkillSelected;
            GameEvents.OnSkillCooldownUpdate -= OnCooldownUpdate;
            GameEvents.OnSkillExecuted -= OnSkillExecuted;
        }

        /// <summary>
        /// Initialize skill bar with player's skills.
        /// </summary>
        public void Initialize(SkillManager skillManager)
        {
            _skillManager = skillManager;

            for (int i = 0; i < skillSlots.Length; i++)
            {
                if (i < skillManager.GetSkillCount())
                {
                    var skill = skillManager.GetSkillAt(i);
                    skillSlots[i].Setup(skill, i + 1); // 1-indexed hotkey
                }
                else
                {
                    skillSlots[i].SetEmpty();
                }
            }
        }

        private void OnSkillSelected(int index)
        {
            // Deselect previous
            if (_currentSelectedIndex >= 0 && _currentSelectedIndex < skillSlots.Length)
            {
                skillSlots[_currentSelectedIndex].SetSelected(false, normalColor);
            }

            _currentSelectedIndex = index;

            // Select new
            if (index >= 0 && index < skillSlots.Length)
            {
                skillSlots[index].SetSelected(true, selectedColor);
            }
        }

        private void OnCooldownUpdate(int index, float remaining)
        {
            if (index >= 0 && index < skillSlots.Length)
            {
                var skill = _skillManager?.GetSkillAt(index);
                float maxCooldown = skill != null ? skill.cooldown : 1f;
                float fillAmount = remaining / maxCooldown;
                skillSlots[index].UpdateCooldown(fillAmount, remaining);
            }
        }

        private void OnSkillExecuted(int index)
        {
            if (index >= 0 && index < skillSlots.Length)
            {
                skillSlots[index].PlayExecuteAnimation();
            }
        }
    }

    /// <summary>
    /// Individual skill slot UI element.
    /// </summary>
    public class SkillSlotUI : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private Image cooldownOverlay;
        [SerializeField] private Text cooldownText;
        [SerializeField] private Text hotkeyText;
        [SerializeField] private Image borderImage;
        [SerializeField] private GameObject selectedGlow;

        private bool _isEmpty = true;

        public void Setup(SkillData skill, int hotkeyNumber)
        {
            _isEmpty = false;

            if (iconImage != null)
            {
                iconImage.sprite = skill.icon;
                iconImage.color = skill.icon != null ? Color.white : skill.skillColor;
                iconImage.enabled = true;
            }

            if (hotkeyText != null)
                hotkeyText.text = hotkeyNumber.ToString();

            if (cooldownOverlay != null)
            {
                cooldownOverlay.fillAmount = 0f;
                cooldownOverlay.enabled = true;
            }

            if (cooldownText != null)
                cooldownText.text = "";

            if (selectedGlow != null)
                selectedGlow.SetActive(false);
        }

        public void SetEmpty()
        {
            _isEmpty = true;

            if (iconImage != null)
                iconImage.enabled = false;
            if (cooldownOverlay != null)
                cooldownOverlay.enabled = false;
            if (cooldownText != null)
                cooldownText.text = "";
            if (hotkeyText != null)
                hotkeyText.text = "";
            if (selectedGlow != null)
                selectedGlow.SetActive(false);
        }

        public void SetSelected(bool selected, Color borderColor)
        {
            if (borderImage != null)
                borderImage.color = borderColor;
            if (selectedGlow != null)
                selectedGlow.SetActive(selected);
        }

        public void UpdateCooldown(float fillAmount, float remainingTime)
        {
            if (cooldownOverlay != null)
                cooldownOverlay.fillAmount = fillAmount;

            if (cooldownText != null)
            {
                if (remainingTime > 0f)
                    cooldownText.text = $"{remainingTime:F1}s";
                else
                    cooldownText.text = "";
            }
        }

        public void PlayExecuteAnimation()
        {
            // Simple scale punch effect
            StartCoroutine(ScalePunch());
        }

        private System.Collections.IEnumerator ScalePunch()
        {
            Vector3 originalScale = transform.localScale;
            transform.localScale = originalScale * 1.2f;
            yield return new WaitForSeconds(0.1f);
            transform.localScale = originalScale;
        }
    }
}
