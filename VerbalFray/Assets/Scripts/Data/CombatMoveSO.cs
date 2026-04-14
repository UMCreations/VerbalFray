using UnityEngine;

namespace VerbalFray.Data
{
    [CreateAssetMenu(fileName = "NewCombatMove", menuName = "VerbalFray/Combat Move")]
    public class CombatMoveSO : ScriptableObject
    {
        [Header("Lexical Info")]
        public string word; // The word to trigger this move (e.g., "PUNCH")
        
        [Header("Combat Stats")]
        public int damage;
        public MoveType moveType;
        
        [Header("Visuals")]
        public string animationTrigger;
        public GameObject impactEffectPrefab;

        public enum MoveType
        {
            Attack,
            Defense,
            Heal,
            Parry
        }
    }
}
