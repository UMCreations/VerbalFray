using UnityEngine;
using VerbalFray.Board;
using VerbalFray.Data;
using System.Collections.Generic;

namespace VerbalFray.Core
{
    public class CombatManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private BoardManager boardManager;
        [SerializeField] private List<CombatMoveSO> moveDatabase = new List<CombatMoveSO>();
        
        // Placeholder for Fighter references
        // [SerializeField] private FighterController playerFighter;
        // [SerializeField] private FighterController enemyFighter;

        private void OnEnable()
        {
            if (boardManager != null)
                boardManager.OnWordSelected += ProcessWord;
        }

        private void OnDisable()
        {
            if (boardManager != null)
                boardManager.OnWordSelected -= ProcessWord;
        }

        private void ProcessWord(string word)
        {
            word = word.ToUpper();
            
            // Search for the word in our combat database
            CombatMoveSO move = moveDatabase.Find(m => m.word.ToUpper() == word);

            if (move != null)
            {
                Debug.Log($"<b>[Combat]</b> Word Confirmed: <color=green>{move.word}</color>! Executing {move.moveType}.");
                ExecuteMove(move);
            }
            else
            {
                Debug.Log($"<b>[Combat]</b> Word '{word}' is not a registered combat move.");
            }
        }

        private void ExecuteMove(CombatMoveSO move)
        {
            // Logic to play animations and apply damage will go here
            // Example:
            // playerFighter.PerformMove(move);
            // enemyFighter.TakeDamage(move.damage);
        }
    }
}
