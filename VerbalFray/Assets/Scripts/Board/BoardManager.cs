using System.Collections.Generic;
using UnityEngine;
using System.Text;
using VerbalFray.Data;

namespace VerbalFray.Board
{
    public class BoardManager : MonoBehaviour
    {
        [SerializeField] private BoardDataSO boardData;
        [SerializeField] private Vector2Int gridSize = new Vector2Int(4, 4);
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private Transform gridParent;

        private List<LetterTile> _allTiles = new List<LetterTile>();
        private List<LetterTile> _currentPath = new List<LetterTile>();
        private bool _isSelecting = false;

        public string CurrentWord
        {
            get
            {
                StringBuilder sb = new StringBuilder();
                foreach (var t in _currentPath) sb.Append(t.Letter);
                return sb.ToString();
            }
        }


        public delegate void WordSelectedEvent(string word);
        public event WordSelectedEvent OnWordSelected;

        private void Start()
        {
            GenerateBoard();
        }

        public void GenerateBoard()
        {
            // Clear existing
            foreach (var tile in _allTiles) Destroy(tile.gameObject);
            _allTiles.Clear();

            if (boardData == null)
            {
                Debug.LogError("No BoardDataSO assigned to BoardManager!");
                return;
            }

            List<string> shuffledDice = new List<string>(boardData.dice);
            // Fisher-Yates shuffle
            for (int i = 0; i < shuffledDice.Count; i++)
            {
                int rnd = Random.Range(i, shuffledDice.Count);
                var temp = shuffledDice[i];
                shuffledDice[i] = shuffledDice[rnd];
                shuffledDice[rnd] = temp;
            }

            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    int index = y * gridSize.x + x;
                    char letter = (index < shuffledDice.Count) ? shuffledDice[index][Random.Range(0, 6)] : 'A';
                    
                    GameObject go = Instantiate(tilePrefab, gridParent);
                    LetterTile tile = go.GetComponent<LetterTile>();
                    tile.Initialize(new Vector2Int(x, y), letter, this);
                    _allTiles.Add(tile);
                }
            }
        }

        public void OnTilePointerDown(LetterTile tile)
        {
            _isSelecting = true;
            _currentPath.Clear();
            AddToPath(tile);
        }

        public void OnTilePointerEnter(LetterTile tile)
        {
            if (!_isSelecting) return;
            if (tile.IsSelected)
            {
                // Check if we are backtracking to the previous tile
                if (_currentPath.Count >= 2 && _currentPath[_currentPath.Count - 2] == tile)
                {
                    RemoveLastFromPath();
                }
                return;
            }

            if (IsAdjacent(_currentPath[_currentPath.Count - 1], tile))
            {
                AddToPath(tile);
            }
        }

        public void OnTilePointerUp(LetterTile tile)
        {
            if (!_isSelecting) return;
            _isSelecting = false;
            
            StringBuilder sb = new StringBuilder();
            foreach (var t in _currentPath) sb.Append(t.Letter);
            
            string word = sb.ToString();
            Debug.Log($"Word Trace Completed: {word}");
            OnWordSelected?.Invoke(word);

            // Reset tile visuals
            foreach (var t in _currentPath) t.SetSelected(false);
            _currentPath.Clear();
        }

        private void AddToPath(LetterTile tile)
        {
            tile.SetSelected(true);
            _currentPath.Add(tile);
            Debug.Log($"Added To Path: {tile.Letter}");
        }

        private void RemoveLastFromPath()
        {
            if (_currentPath.Count == 0) return;
            LetterTile last = _currentPath[_currentPath.Count - 1];
            last.SetSelected(false);
            _currentPath.RemoveAt(_currentPath.Count - 1);
        }

        private bool IsAdjacent(LetterTile tile1, LetterTile tile2)
        {
            Vector2Int diff = tile1.GridIndex - tile2.GridIndex;
            return Mathf.Abs(diff.x) <= 1 && Mathf.Abs(diff.y) <= 1;
        }
    }
}
