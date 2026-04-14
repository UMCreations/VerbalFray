using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

namespace VerbalFray.Board
{
    public class LetterTile : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerUpHandler
    {
        [SerializeField] private TextMeshProUGUI letterText;
        [SerializeField] private Image background;
        
        [Header("Visual Colors")]
        public Color normalColor = Color.white;
        public Color hoverColor = new Color(0.9f, 0.9f, 0.9f);
        public Color selectedColor = new Color(0.5f, 0.8f, 1f);

        private Vector2Int _gridIndex;
        private char _letter;
        private bool _isSelected;
        private BoardManager _boardManager;

        public Vector2Int GridIndex => _gridIndex;
        public char Letter => _letter;
        public bool IsSelected => _isSelected;

        public void Initialize(Vector2Int index, char letter, BoardManager manager)
        {
            _gridIndex = index;
            _letter = letter;
            _boardManager = manager;
            
            letterText.text = letter.ToString().ToUpper();
            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            background.color = _isSelected ? selectedColor : normalColor;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _boardManager.OnTilePointerDown(this);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _boardManager.OnTilePointerEnter(this);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _boardManager.OnTilePointerUp(this);
        }
    }
}
