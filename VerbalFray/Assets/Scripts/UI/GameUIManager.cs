using UnityEngine;
using TMPro;
using VerbalFray.Board;
using System.Text;
using System.Collections.Generic;

namespace VerbalFray.UI
{
    public class GameUIManager : MonoBehaviour
    {
        [SerializeField] private BoardManager boardManager;
        [SerializeField] private TextMeshProUGUI currentWordText;
        
        private StringBuilder _sb = new StringBuilder();

        private void Update()
        {
            if (boardManager != null && currentWordText != null)
            {
                currentWordText.text = boardManager.CurrentWord;
            }
        }
    }
}

