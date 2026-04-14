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
        
        [Header("Debug/Testing")]
        [SerializeField] private string debugForceWord = ""; 
        [SerializeField] private int minWordLength = 3;

        [Header("Seeding Settings")]
        [SerializeField] private bool useSmartSeeding = true;
        [SerializeField] private int maxWordsToSeed = 2;

        [Header("Juice & Mechanics")]
        [SerializeField] private int maxShuffleCharges = 3;
        private int _currentShuffleCharges;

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

        private void Awake()
        {
            _currentShuffleCharges = maxShuffleCharges;
        }

        private void Start()
        {
            GenerateBoard();
        }

        public void ShuffleBoard()
        {
            if (_currentShuffleCharges > 0)
            {
                _currentShuffleCharges--;
                Debug.Log($"<b>[Board]</b> Shuffling! Charges remaining: {_currentShuffleCharges}");
                GenerateBoard();
            }
            else
            {
                Debug.Log("<b>[Board]</b> No shuffle charges remaining!");
            }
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

            // Initialize grid with nulls
            char[,] gridLetters = new char[gridSize.x, gridSize.y];
            
            if (useSmartSeeding && boardData != null && boardData.guaranteedMoves != null)
            {
                SeedValidWords(gridLetters);
            }

            for (int y = 0; y < gridSize.y; y++)
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    int index = y * gridSize.x + x;
                    char letter = gridLetters[x, y];
                    
                    // Fallback to random if not seeded
                    if (letter == '\0')
                    {
                        letter = (index < shuffledDice.Count) ? shuffledDice[index][Random.Range(0, 6)] : 'A';
                    }
                    
                    // Force word injection for testing (highest priority)
                    if (!string.IsNullOrEmpty(debugForceWord) && index < debugForceWord.Length)
                    {
                        letter = char.ToUpper(debugForceWord[index]);
                    }

                    GameObject go = Instantiate(tilePrefab, gridParent);
                    LetterTile tile = go.GetComponent<LetterTile>();
                    tile.Initialize(new Vector2Int(x, y), letter, this);
                    _allTiles.Add(tile);
                }
            }
        }

        private void SeedValidWords(char[,] grid)
        {
            if (boardData.guaranteedMoves.Count == 0) return;

            int wordsToSeed = Mathf.Min(maxWordsToSeed, boardData.guaranteedMoves.Count);
            HashSet<Vector2Int> occupied = new HashSet<Vector2Int>();

            // Shuffle moves to pick different ones each time
            List<CombatMoveSO> shuffledMoves = new List<CombatMoveSO>(boardData.guaranteedMoves);
            for (int i = 0; i < shuffledMoves.Count; i++)
            {
                int rnd = Random.Range(i, shuffledMoves.Count);
                var temp = shuffledMoves[i];
                shuffledMoves[i] = shuffledMoves[rnd];
                shuffledMoves[rnd] = temp;
            }

            for (int i = 0; i < wordsToSeed; i++)
            {
                string word = shuffledMoves[i].word.ToUpper();
                
                // Find a starting point
                Vector2Int currentPos = new Vector2Int(Random.Range(0, gridSize.x), Random.Range(0, gridSize.y));
                
                // Simple random walk to place the word
                for (int len = 0; len < word.Length; len++)
                {
                    if (occupied.Contains(currentPos)) break; // Stop seeding this word if we hit a wall
                    
                    grid[currentPos.x, currentPos.y] = word[len];
                    occupied.Add(currentPos);

                    // Move to a random neighbor for the next letter
                    List<Vector2Int> neighbors = GetUnoccupiedNeighbors(currentPos, occupied);
                    if (neighbors.Count == 0) break;
                    currentPos = neighbors[Random.Range(0, neighbors.Count)];
                }
            }
        }

        private List<Vector2Int> GetUnoccupiedNeighbors(Vector2Int pos, HashSet<Vector2Int> occupied)
        {
            List<Vector2Int> results = new List<Vector2Int>();
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    if (x == 0 && y == 0) continue;
                    Vector2Int n = new Vector2Int(pos.x + x, pos.y + y);
                    if (n.x >= 0 && n.x < gridSize.x && n.y >= 0 && n.y < gridSize.y && !occupied.Contains(n))
                    {
                        results.Add(n);
                    }
                }
            }
            return results;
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
            
            string word = CurrentWord.ToUpper();
            
            if (word.Length >= minWordLength)
            {
                Debug.Log($"<b>[Board]</b> Word Trace Completed: <color=yellow>{word}</color>");
                OnWordSelected?.Invoke(word);
            }
            else
            {
                Debug.Log($"<b>[Board]</b> Word '{word}' is too short (Min: {minWordLength}).");
            }

            // Reset tile visuals
            foreach (var t in _currentPath) t.SetSelected(false);
            _currentPath.Clear();
        }

        public char GetLetterAt(Vector2Int pos)
        {
            int index = pos.y * gridSize.x + pos.x;
            if (index >= 0 && index < _allTiles.Count)
            {
                return _allTiles[index].Letter;
            }
            return '\0';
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
            if (tile1 == tile2) return false;
            Vector2Int diff = tile1.GridIndex - tile2.GridIndex;
            return Mathf.Abs(diff.x) <= 1 && Mathf.Abs(diff.y) <= 1;
        }
    }
}
