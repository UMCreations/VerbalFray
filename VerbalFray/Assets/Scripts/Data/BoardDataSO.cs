using UnityEngine;

namespace VerbalFray.Data
{
    [CreateAssetMenu(fileName = "NewBoardData", menuName = "VerbalFray/Board Data")]
    public class BoardDataSO : ScriptableObject
    {
        [Tooltip("16 dice for a 4x4 board. Each string should have 6 letters.")]
        public string[] dice = new string[]
        {
            "PUNCHI", "KICKLO", "BLOCKE", "PARRYS",
            "HEALST", "GUARDJ", "FISTEO", "SLASHM",
            "PUNCHI", "KICKLO", "BLOCKE", "PARRYS",
            "HEALST", "GUARDJ", "FISTEO", "SLASHM"
        };
    }
}
