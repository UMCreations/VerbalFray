using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Text;
using VerbalFray.Data;

namespace VerbalFray.Board
{
    public class BoardManager : MonoBehaviour
    {
        [SerializeField] private BoardDataSO boardData;
        [Header("Board Config")]
        [SerializeField] private Vector2Int gridSize = new Vector2Int(4, 4);
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private Transform gridParent;
        public Vector2Int GridSize => gridSize;
        
        [Header("Debug/Testing")]
        [SerializeField] private string debugForceWord = ""; 
        [SerializeField] private int minWordLength = 3;

        [Header("Seeding Settings")]
        [SerializeField] private bool useSmartSeeding = true;
        [SerializeField] private int maxWordsToSeed = 8;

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
                    
                    // If the letter was seeded, it's NOT a placeholder
                    bool isPlaceholder = (gridLetters[x, y] == '\0');
                    tile.Initialize(new Vector2Int(x, y), letter, this);
                    tile.SetLetter(letter, isPlaceholder); 
                    
                    _allTiles.Add(tile);
                }
            }
        }

        private void SeedValidWords(char[,] grid)
        {
            if (boardData.guaranteedMoves.Count == 0) return;

            // Shuffle moves
            List<CombatMoveSO> shuffledMoves = new List<CombatMoveSO>(boardData.guaranteedMoves);
            shuffledMoves = shuffledMoves.OrderBy(x => Random.value).ToList();

            int wordsSeeded = 0;
            foreach (var move in shuffledMoves)
            {
                if (wordsSeeded >= maxWordsToSeed) break;

                if (TryPlaceWordOnGrid(move.word.ToUpper(), grid))
                {
                    wordsSeeded++;
                }
            }
            Debug.Log($"<b>[Board]</b> Density Seeding Complete. Placed {wordsSeeded} words.");
        }

        private bool TryPlaceWordOnGrid(string word, char[,] grid)
        {
            int totalTiles = gridSize.x * gridSize.y;
            List<int> indices = Enumerable.Range(0, totalTiles).OrderBy(x => Random.value).ToList();

            foreach (int i in indices)
            {
                Vector2Int startPos = new Vector2Int(i % gridSize.x, i / gridSize.x);
                if (RecursiveWordPlacementOnGrid(word, 0, startPos, new HashSet<Vector2Int>(), grid, out List<Vector2Int> path))
                {
                    // Success! Commit letters to the char grid
                    foreach (var pos in path)
                    {
                        grid[pos.x, pos.y] = word[path.IndexOf(pos)];
                    }
                    return true;
                }
            }
            return false;
        }

        private bool RecursiveWordPlacementOnGrid(string word, int charIndex, Vector2Int pos, HashSet<Vector2Int> used, char[,] grid, out List<Vector2Int> path)
        {
            path = new List<Vector2Int>();

            if (pos.x < 0 || pos.x >= gridSize.x || pos.y < 0 || pos.y >= gridSize.y || used.Contains(pos)) return false;

            // Check if grid tile is empty OR matches current character (allowing overlap)
            char currentGridChar = grid[pos.x, pos.y];
            if (currentGridChar != '\0' && currentGridChar != word[charIndex]) return false;

            used.Add(pos);
            path.Add(pos);

            if (charIndex == word.Length - 1) return true;

            List<Vector2Int> neighbors = GetShuffledNeighbors(pos);
            foreach (var nextPos in neighbors)
            {
                if (RecursiveWordPlacementOnGrid(word, charIndex + 1, nextPos, used, grid, out List<Vector2Int> subPath))
                {
                    path.AddRange(subPath);
                    return true;
                }
            }

            used.Remove(pos);
            return false;
        }

        private List<Vector2Int> GetShuffledNeighbors(Vector2Int pos)
        {
            List<Vector2Int> neighbors = new List<Vector2Int>();
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    neighbors.Add(new Vector2Int(pos.x + dx, pos.y + dy));
                }
            }
            return neighbors.OrderBy(x => Random.value).ToList();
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
