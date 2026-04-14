using UnityEngine;

namespace VerbalFray.Data
{
    [CreateAssetMenu(fileName = "NewBoardData", menuName = "VerbalFray/Board Data")]
    public class BoardDataSO : ScriptableObject
    {
        [Header("Guaranteed Combat Moves")]
        [Tooltip("These words will be 'snaked' into the board for the player to find easily.")]
        public System.Collections.Generic.List<CombatMoveSO> guaranteedMoves;

        [Header("Dice Distribution")]
        [Tooltip("Standard 4x4 distributions for non-seeded tiles.")]
        public string[] dice = new string[]
        {
            "AAEEGN", "ABBJOO", "ACHOPS", "AFFKPS",
            "AOOTTW", "CIMOTU", "DEILRX", "DELRVY",
            "DISTTY", "EEGHNW", "EEINSU", "EHRTVW",
            "EIOSST", "ELRTTY", "HIMNQU", "HLNNRZ"
        };
    }
}
