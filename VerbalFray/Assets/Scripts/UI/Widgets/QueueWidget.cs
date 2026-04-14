using System.Collections.Generic;
using UnityEngine;
using VerbalFray.Core;
using VerbalFray.Data;
using TMPro;

namespace VerbalFray.UI.Widgets
{
    public class QueueWidget : MonoBehaviour
    {
        public enum TargetFighter { Player, Enemy }

        [Header("Settings")]
        [SerializeField] private TargetFighter target;
        [SerializeField] private TextMeshProUGUI queueText;
        [SerializeField] private string arrowPrefix = "→ ";

        private CombatManager _combatManager;

        private void Start()
        {
            _combatManager = FindFirstObjectByType<CombatManager>();
            
            if (_combatManager != null)
            {
                if (target == TargetFighter.Player)
                    _combatManager.OnPlayerQueueChanged += UpdateQueueUI;
                else
                    _combatManager.OnEnemyQueueChanged += UpdateQueueUI;
            }

            queueText.text = ""; // Start empty
        }

        private void UpdateQueueUI(IEnumerable<CombatMoveSO> queue)
        {
            if (queueText == null) return;

            string text = "";
            foreach (var move in queue)
            {
                text += arrowPrefix + move.word.ToUpper() + "\n";
            }
            
            queueText.text = text;
        }

        private void OnDestroy()
        {
            if (_combatManager != null)
            {
                if (target == TargetFighter.Player)
                    _combatManager.OnPlayerQueueChanged -= UpdateQueueUI;
                else
                    _combatManager.OnEnemyQueueChanged -= UpdateQueueUI;
            }
        }
    }
}
