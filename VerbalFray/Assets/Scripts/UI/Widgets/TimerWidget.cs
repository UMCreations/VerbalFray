using UnityEngine;
using UnityEngine.UI;
using VerbalFray.Core;
using TMPro;

namespace VerbalFray.UI.Widgets
{
    public class TimerWidget : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private Image radialFill;

        private CombatManager _combatManager;

        private void Start()
        {
            _combatManager = FindFirstObjectByType<CombatManager>();
        }

        private void Update()
        {
            if (_combatManager == null) return;

            float remaining = _combatManager.MatchTimer;
            float total = _combatManager.MatchDuration;

            // Update Text (m:ss format)
            if (timerText != null)
            {
                int minutes = Mathf.FloorToInt(remaining / 60);
                int seconds = Mathf.FloorToInt(remaining % 60);
                timerText.text = string.Format("{0:0}:{1:00}", minutes, seconds);
            }

            // Update Radial Fill
            if (radialFill != null)
            {
                radialFill.fillAmount = remaining / total;
                
                // Optional: Change color to red when low on time
                if (remaining < 10f) radialFill.color = Color.red;
            }
        }
    }
}
