using UnityEngine;
using VerbalFray.UI.Widgets;
using VerbalFray.Core;

namespace VerbalFray.UI.Panels
{
    public class CombatHUD : UIPanel
    {
        [Header("Fighter Widgets")]
        [SerializeField] private HealthBarWidget playerHealthBar;
        [SerializeField] private HealthBarWidget enemyHealthBar;

        [Header("Scene References")]
        [SerializeField] private FighterController playerFighter;
        [SerializeField] private FighterController enemyFighter;

        protected override void OnPanelOpened()
        {
            // Auto-find fighters if not assigned
            if (playerFighter == null || enemyFighter == null)
            {
                var combatManager = FindFirstObjectByType<CombatManager>();
                // In a production app, we would get these from a Game State reference
            }

            if (playerFighter != null) playerHealthBar.Initialize(playerFighter);
            if (enemyFighter != null) enemyHealthBar.Initialize(enemyFighter);
        }
    }
}
