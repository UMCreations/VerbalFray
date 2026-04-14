using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VerbalFray.Data;
using VerbalFray.Board;

namespace VerbalFray.Core
{
    public class SimpleEnemyAI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CombatManager combatManager;
        [SerializeField] private BoardManager boardManager;
        [SerializeField] private List<CombatMoveSO> aiMovePool;

        [Header("Settings")]
        [SerializeField] private float minThinkTime = 3f;
        [SerializeField] private float maxThinkTime = 6f;
        [SerializeField] private bool isActive = true;

        private void Start()
        {
            if (combatManager == null) combatManager = FindFirstObjectByType<CombatManager>();
            if (boardManager == null) boardManager = FindFirstObjectByType<BoardManager>();

            if (isActive) StartCoroutine(AICycle());
        }

        private IEnumerator AICycle()
        {
            while (isActive)
            {
                float waitTime = Random.Range(minThinkTime, maxThinkTime);
                yield return new WaitForSeconds(waitTime);

                // 1. Find all moves from the pool that exist on the current board
                List<CombatMoveSO> availableMoves = GetAvailableMovesOnBoard();

                if (availableMoves.Count > 0)
                {
                    // 2. Pick a random one from the "Found" list
                    CombatMoveSO selectedMove = availableMoves[Random.Range(0, availableMoves.Count)];
                    combatManager.EnqueueEnemyMove(selectedMove);
                    Debug.Log($"<b>[Fair AI]</b> 'Found' and loaded: <color=yellow>{selectedMove.word.ToUpper()}</color>");
                }
                else
                {
                    Debug.Log("<b>[Fair AI]</b> Thinking... but couldn't find any valid words on the board.");
                }
            }
        }

        private List<CombatMoveSO> GetAvailableMovesOnBoard()
        {
            List<CombatMoveSO> results = new List<CombatMoveSO>();
            
            // Access board tiles (Assuming BoardManager has a way to get tiles)
            // Note: I'll use a simple letter check for now if tiles aren't exposed, 
            // but the best way is recursive DFS.
            
            foreach (var move in aiMovePool)
            {
                if (CanSpellWord(move.word.ToUpper()))
                {
                    results.Add(move);
                }
            }
            return results;
        }

        private bool CanSpellWord(string word)
        {
            Vector2Int size = boardManager.GridSize;
            // Simple DFS solver
            for (int y = 0; y < size.y; y++)
            {
                for (int x = 0; x < size.x; x++)
                {
                    if (CheckWordFromPosition(word, 0, new Vector2Int(x, y), new HashSet<Vector2Int>()))
                        return true;
                }
            }
            return false;
        }

        private bool CheckWordFromPosition(string word, int charIndex, Vector2Int pos, HashSet<Vector2Int> used)
        {
            Vector2Int size = boardManager.GridSize;
            if (charIndex >= word.Length) return true;
            
            // Check bounds
            if (pos.x < 0 || pos.x >= size.x || pos.y < 0 || pos.y >= size.y) return false;
            if (used.Contains(pos)) return false;

            // Get tile letter (Need a reference to the actual letters on the board)
            char tileChar = char.ToUpper(boardManager.GetLetterAt(pos));
            
            if (tileChar != word[charIndex]) return false;

            used.Add(pos);

            // Check all 8 directions
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    if (CheckWordFromPosition(word, charIndex + 1, new Vector2Int(pos.x + dx, pos.y + dy), new HashSet<Vector2Int>(used)))
                        return true;
                }
            }
            return false;
        }

        public void SetActive(bool active)
        {
            isActive = active;
            if (isActive)
            {
                StopAllCoroutines();
                StartCoroutine(AICycle());
            }
        }
    }
}
