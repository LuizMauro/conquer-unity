using UnityEngine;
using UnityEngine.UI;
using ConquerOnline.Core;

namespace ConquerOnline.UI
{
    /// <summary>
    /// Central UI manager that updates all HUD elements.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("HP Bar")]
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Text hpText;
        [SerializeField] private Image hpFill;

        [Header("MP Bar")]
        [SerializeField] private Slider mpSlider;
        [SerializeField] private Text mpText;
        [SerializeField] private Image mpFill;

        [Header("XP Bar")]
        [SerializeField] private Slider xpSlider;
        [SerializeField] private Text xpText;

        [Header("Level")]
        [SerializeField] private Text levelText;

        [Header("Potions")]
        [SerializeField] private Text healthPotionCountText;
        [SerializeField] private Text manaPotionCountText;

        [Header("Silver")]
        [SerializeField] private Text silverText;

        private void OnEnable()
        {
            GameEvents.OnHealthChanged += UpdateHP;
            GameEvents.OnManaChanged += UpdateMP;
            GameEvents.OnExperienceChanged += UpdateXP;
            GameEvents.OnLevelUp += UpdateLevel;
            GameEvents.OnHealthPotionChanged += UpdateHealthPotions;
            GameEvents.OnManaPotionChanged += UpdateManaPotions;
            GameEvents.OnSilverChanged += UpdateSilver;
        }

        private void OnDisable()
        {
            GameEvents.OnHealthChanged -= UpdateHP;
            GameEvents.OnManaChanged -= UpdateMP;
            GameEvents.OnExperienceChanged -= UpdateXP;
            GameEvents.OnLevelUp -= UpdateLevel;
            GameEvents.OnHealthPotionChanged -= UpdateHealthPotions;
            GameEvents.OnManaPotionChanged -= UpdateManaPotions;
            GameEvents.OnSilverChanged -= UpdateSilver;
        }

        private void UpdateHP(int current, int max)
        {
            if (hpSlider != null)
                hpSlider.value = (float)current / max;
            if (hpText != null)
                hpText.text = $"{current}/{max}";
        }

        private void UpdateMP(int current, int max)
        {
            if (mpSlider != null)
                mpSlider.value = (float)current / max;
            if (mpText != null)
                mpText.text = $"{current}/{max}";
        }

        private void UpdateXP(int current, int required, int level)
        {
            if (xpSlider != null)
                xpSlider.value = (float)current / required;
            if (xpText != null)
                xpText.text = $"{current}/{required}";
        }

        private void UpdateLevel(int level)
        {
            if (levelText != null)
                levelText.text = $"LV. {level}";
        }

        private void UpdateHealthPotions(int count)
        {
            if (healthPotionCountText != null)
                healthPotionCountText.text = $"x{count}";
        }

        private void UpdateManaPotions(int count)
        {
            if (manaPotionCountText != null)
                manaPotionCountText.text = $"x{count}";
        }

        private void UpdateSilver(int amount)
        {
            if (silverText != null)
                silverText.text = amount.ToString();
        }
    }
}
