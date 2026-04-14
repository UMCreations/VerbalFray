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
        
        [Header("Fighters")]
        [SerializeField] private FighterController playerFighter;
        [SerializeField] private FighterController enemyFighter;

        [Header("Match Settings")]
        [SerializeField] private float matchDuration = 120f;
        private float _matchTimer;
        private bool _isMatchActive = true;

        public float MatchTimer => _matchTimer;
        public float MatchDuration => matchDuration;

        public event System.Action<IEnumerable<CombatMoveSO>> OnPlayerQueueChanged;
        public event System.Action<IEnumerable<CombatMoveSO>> OnEnemyQueueChanged;

        [Header("Queue Settings")]
        [SerializeField] private float combatInterval = 1.5f;
        
        private Queue<CombatMoveSO> _playerQueue = new Queue<CombatMoveSO>();
        private Queue<CombatMoveSO> _enemyQueue = new Queue<CombatMoveSO>();
        private float _timer;

        private void OnEnable()
        {
            if (boardManager != null)
                boardManager.OnWordSelected += ProcessPlayerWord;

            if (playerFighter != null) playerFighter.OnDeath += EndMatch;
            if (enemyFighter != null) enemyFighter.OnDeath += EndMatch;
        }

        private void OnDisable()
        {
            if (boardManager != null)
                boardManager.OnWordSelected -= ProcessPlayerWord;

            if (playerFighter != null) playerFighter.OnDeath -= EndMatch;
            if (enemyFighter != null) enemyFighter.OnDeath -= EndMatch;
        }

        private void Start()
        {
            _matchTimer = matchDuration;
        }

        private void Update()
        {
            if (!_isMatchActive) return;

            // Countdown Match Timer
            _matchTimer -= Time.deltaTime;
            if (_matchTimer <= 0)
            {
                _matchTimer = 0;
                EndMatch();
                return;
            }

            // Combat Interval Timer
            _timer += Time.deltaTime;
            if (_timer >= combatInterval)
            {
                ExecuteQueuedMoves();
                _timer = 0;
            }
        }

        private void ProcessPlayerWord(string word)
        {
            word = word.ToUpper();
            CombatMoveSO move = moveDatabase.Find(m => m.word.ToUpper() == word);

            if (move != null)
            {
                _playerQueue.Enqueue(move);
                OnPlayerQueueChanged?.Invoke(_playerQueue);
                Debug.Log($"<b>[Queue]</b> Player loaded: <color=green>{move.word}</color> ({_playerQueue.Count} in queue)");
            }
        }

        // This would be called by the network or AI for the opponent
        public void EnqueueEnemyMove(CombatMoveSO move)
        {
            _enemyQueue.Enqueue(move);
            OnEnemyQueueChanged?.Invoke(_enemyQueue);
            Debug.Log($"<b>[Queue]</b> Enemy loaded: <color=red>{move.word}</color> ({_enemyQueue.Count} in queue)");
        }

        private void ExecuteQueuedMoves()
        {
            bool playerHasMove = _playerQueue.Count > 0;
            bool enemyHasMove = _enemyQueue.Count > 0;

            if (!playerHasMove && !enemyHasMove) return;

            CombatMoveSO pMove = null;
            if (playerHasMove)
            {
                pMove = _playerQueue.Dequeue();
                OnPlayerQueueChanged?.Invoke(_playerQueue);
            }

            CombatMoveSO eMove = null;
            if (enemyHasMove)
            {
                eMove = _enemyQueue.Dequeue();
                OnEnemyQueueChanged?.Invoke(_enemyQueue);
            }

            ResolveSimultaneousCombat(pMove, eMove);
        }

        private void ResolveSimultaneousCombat(CombatMoveSO pMove, CombatMoveSO eMove)
        {
            // 1. Handle Edge Case: Word Clash (Same move cancels out)
            if (pMove != null && eMove != null && pMove.word.Equals(eMove.word, System.StringComparison.OrdinalIgnoreCase))
            {
                Debug.Log($"<b>[CLASH]</b> Both used {pMove.word.ToUpper()}! Attacks canceled.");
                // Play a clash sound/FX here if desired
                return;
            }

            // 2. Prepare multipliers
            float pDmgMult = 1f;
            float eDmgMult = 1f;
            float pHealMult = 1f;
            float eHealMult = 1f;

            // 3. Check Interactions
            if (pMove != null && eMove != null)
            {
                // Player Attack vs Enemy Defense
                if (pMove.moveType == CombatMoveSO.MoveType.Attack && eMove.moveType == CombatMoveSO.MoveType.Defense)
                {
                    pDmgMult = 0.2f; // Blocked!
                    Debug.Log("<b>[COMBAT]</b> Enemy Blocked the attack!");
                }
                // Enemy Attack vs Player Defense
                if (eMove.moveType == CombatMoveSO.MoveType.Attack && pMove.moveType == CombatMoveSO.MoveType.Defense)
                {
                    eDmgMult = 0.2f; // Blocked!
                    Debug.Log("<b>[COMBAT]</b> Player Blocked the attack!");
                }

                // Parry Logic (Counter)
                if (pMove.moveType == CombatMoveSO.MoveType.Attack && eMove.moveType == CombatMoveSO.MoveType.Parry)
                {
                    pDmgMult = 0;
                    playerFighter.TakeDamage((int)(pMove.damage * 0.5f));
                    Debug.Log("<b>[PARRY]</b> Enemy Parried! Player takes recoil damage.");
                }
                if (eMove.moveType == CombatMoveSO.MoveType.Attack && pMove.moveType == CombatMoveSO.MoveType.Parry)
                {
                    eDmgMult = 0;
                    enemyFighter.TakeDamage((int)(eMove.damage * 0.5f));
                    Debug.Log("<b>[PARRY]</b> Player Parried! Enemy takes recoil damage.");
                }

                // Interrupted Healing
                if (pMove.moveType == CombatMoveSO.MoveType.Heal && eMove.moveType == CombatMoveSO.MoveType.Attack)
                {
                    pHealMult = 0.25f;
                    Debug.Log("<b>[INTERRUPT]</b> Player's heal was interrupted by an attack!");
                }
                if (eMove.moveType == CombatMoveSO.MoveType.Heal && pMove.moveType == CombatMoveSO.MoveType.Attack)
                {
                    eHealMult = 0.25f;
                    Debug.Log("<b>[INTERRUPT]</b> Enemy's heal was interrupted by an attack!");
                }
            }

            // 4. Apply Final Results
            if (pMove != null) ApplyMoveResult(pMove, playerFighter, enemyFighter, pDmgMult, pHealMult);
            if (eMove != null) ApplyMoveResult(eMove, enemyFighter, playerFighter, eDmgMult, eHealMult);
        }

        private void ApplyMoveResult(CombatMoveSO move, FighterController attacker, FighterController target, float dmgMult, float healMult)
        {
            switch (move.moveType)
            {
                case CombatMoveSO.MoveType.Attack:
                    target.TakeDamage((int)(move.damage * dmgMult));
                    break;
                case CombatMoveSO.MoveType.Heal:
                    attacker.Heal((int)(move.damage * healMult));
                    break;
                default:
                    // defense/parry handled by multipliers above
                    break;
            }
            
            // Still play animations even if damage is 0 (for visuals)
            attacker.ExecuteMove(move, target); 
        }

        private void EndMatch()
        {
            if (!_isMatchActive) return;
            _isMatchActive = false;

            Debug.Log("<b>[MATCH END]</b> Time is up or a KO occurred!");

            // Determine winner based on health percentage
            float playerHPPercent = (float)playerFighter.CurrentHealth / playerFighter.MaxHealth;
            float enemyHPPercent = (float)enemyFighter.CurrentHealth / enemyFighter.MaxHealth;

            if (playerHPPercent > enemyHPPercent)
            {
                Debug.Log($"<color=green>WINNER: PLAYER</color> ({playerFighter.CurrentHealth} HP remaining)");
            }
            else if (enemyHPPercent > playerHPPercent)
            {
                Debug.Log($"<color=red>WINNER: ENEMY</color> ({enemyFighter.CurrentHealth} HP remaining)");
            }
            else
            {
                Debug.Log("<color=yellow>DRAW!</color> Both fighters have equal health.");
            }
            
            // Disable board interaction
            // boardManager.SetEnabled(false); 
        }
    }
}
