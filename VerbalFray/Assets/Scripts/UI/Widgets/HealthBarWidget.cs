using UnityEngine;
using UnityEngine.UI;
using VerbalFray.Core;
using TMPro;

namespace VerbalFray.UI.Widgets
{
    public class HealthBarWidget : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider hpSlider;
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private Image fillImage;

        [Header("Colors")]
        [SerializeField] private Color fullColor = Color.green;
        [SerializeField] private Color lowColor = Color.red;

        private FighterController _targetFighter;

        public void Initialize(FighterController fighter)
        {
            if (_targetFighter != null)
            {
                _targetFighter.OnHealthChanged -= UpdateUI;
            }

            _targetFighter = fighter;
            _targetFighter.OnHealthChanged += UpdateUI;

            // Initial sync
            UpdateUI(_targetFighter.CurrentHealth, _targetFighter.MaxHealth);
        }

        private void UpdateUI(int current, int max)
        {
            float percent = (float)current / max;
            hpSlider.value = percent;

            if (hpText != null)
            {
                hpText.text = $"{current} / {max}";
            }

            if (fillImage != null)
            {
                fillImage.color = Color.Lerp(lowColor, fullColor, percent);
            }
        }

        private void OnDestroy()
        {
            if (_targetFighter != null)
            {
                _targetFighter.OnHealthChanged -= UpdateUI;
            }
        }
    }
}
