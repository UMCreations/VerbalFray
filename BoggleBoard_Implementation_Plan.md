# 🧩 Boggle Board & Gameplay Implementation Plan

This document details the technical setup for the lexical grid system in **Verbal Fray**.

---

## 1. Scene Visual Hierarchy
A clean UI setup is critical for the "game feel" of word selection.

- **`BoardCanvas` (Canvas)**
    - **`GridContainer` (Panel)**
        - Component: `GridLayoutGroup` (Cell Size: 150x150, Constraint: Fixed Column Count = 4).
        - Component: `ContentSizeFitter` (Horizontal/Vertical Fit: Preferred).
        - **`TilePrefab` (Image)**
            - Component: `LetterTile.cs`
            - Child: `TextMeshProUGUI` (The Letter).
    - **`SelectionFeedback` (Empty)**
        - Component: `LineRenderer` or custom UI line drawer to connect selected tiles.
    - **`WordPreview` (TMPro Text)**: Shows the currently traced word in real-time.

---

## 2. Scripting Architecture

### A. `LetterTile.cs`
Handles individual tile behavior and input detection.
- **State**: `Index` (x, y), `Letter` (char), `IsSelected` (bool).
- **Events**: `OnTilePointerDown`, `OnTilePointerEnter`.
- **Logic**: Notifies the `BoardManager` when the user interacts with it.

### B. `BoardManager.cs`
The brain of the selection logic.
- **Initialization**: 
    - Holds the "Boggle Dice" data (16 arrays of 6 letters).
    - Randomizes and populates tiles on `Start()`.
- **Selection Logic**:
    - `List<LetterTile> currentSelectionPath`: Tracks the order of tiles touched.
    - `ValidateAdjacency(Tile last, Tile next)`: Ensures the next tile is a neighbor.
    - `OnSelectionComplete()`: Clears the path and notifies the Combat Manager.

### C. `WordLibrary.cs` (ScriptableObject)
- Contains a `List<CombatMoveSO>`.
- `IsValidMove(string word)`: Quick lookup function.

---

## 3. The "Boggle Dice" Distribution
To ensure the board is actually playable, we use standard letter distributions.
- **Example Dice**:
    - Die 1: R, I, F, O, B, X
    - Die 2: I, F, E, H, E, E
    - ... (Total 16 dice)

---

## 4. Key Mechanics Implementation

### Adjacency Check
```csharp
bool IsAdjacent(Vector2Int pos1, Vector2Int pos2) {
    int dx = Mathf.Abs(pos1.x - pos2.x);
    int dy = Mathf.Abs(pos1.y - pos2.y);
    return dx <= 1 && dy <= 1 && (dx + dy > 0);
}
```

### The Shuffle Charge Logic
- **`ShuffleGrid()`**: 
    1. Check if `shuffleCharges > 0`.
    2. Re-randomize letters.
    3. Trigger a "Shake" or "Fade" animation on all tiles.
    4. Decrement charge.

---

## 5. Development Steps (Phase 1.1)
1. [ ] Create a mockup of the 4x4 grid in the Unity Editor.
2. [ ] Write the `LetterTile` script for input detection.
3. [ ] Implement the `BoardManager` logic to log the words being spelled to the console.
4. [ ] Implement the adjacency constraint.
