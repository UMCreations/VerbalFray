# ⚔️ Verbal Fray: Architecture & Implementation Plan

This document outlines the software architecture and development roadmap for **Verbal Fray**, a turn-based PvP game merging word search (Boggle) mechanics with combat systems.

---

## 1. Core Architecture Overview
The game follows a **Data-Driven Architecture** using ScriptableObjects for move definitions and a **State Machine** for turn management.

### Key Architectural Pillars:
- **Game Manager (State Machine)**: Orchestrates the high-level flow (Turn Start -> Player Input -> Combat Execution -> Turn End).
- **Board Manager**: Handles the lexical grid generation, letter randomization, and selection interactions.
- **Combat Manager**: Processes validated words and translates them into health point (HP) changes and animation triggers.
- **Move Database**: A collection of ScriptableObjects defining the "Combat Dictionary."

---

## 2. Component Design

### A. Data Layer (`CombatMoveSO`)
Every valid word in the game is backed by a ScriptableObject data asset.
- **Word Identifier**: The string required to trigger the move (e.g., "PUNCH").
- **Damage Value**: The raw HP impact on the opponent.
- **Move Type**: Classification (Attack, Defense, Heal, Parry).
- **Animation Trigger**: String key for the Animator component.
- **FX Prefab**: Visual effects to spawn on impact.

### B. Grid Logic (`BoardManager`)
- **Letter Generation**: Uses weighted randomization based on English letter frequency (standard Boggle dice distributions) to ensure board playability.
- **Word Tracing**: Tracks the path of the user's touch/cursor through adjacent tiles.
- **Validation Engine**: Cross-references the traced string against the `CombatMoveSO` database.

### C. Combat Engine (`CombatManager`)
- **Turn Queue**: Stores found words to be executed sequentially or as a "Combo."
- **Health Systems**: Modular component attached to player characters to handle HP reduction and "isDead" events.
- **Action Resolver**: Calculates final damage based on current state (e.g., if Opponent is in "Block" state, reduce incoming "Punch" damage).

---

## 3. Implementation Roadmap

### Phase 1: Foundations
- [ ] Setup folder structure (`Scripts/SO`, `Scripts/Managers`, `Scripts/UI`).
- [ ] Create `CombatMoveSO` base class.
- [ ] Implement `FighterController` with simple Idle/Attack/Hit animations.

### Phase 2: The Grid (Lexical Engine)
- [ ] Build a 4x4 grid UI using `GridLayoutGroup`.
- [ ] Implement `LetterTile` logic (Hover effects, Letter assignment).
- [ ] Create `WordSelector` to handle line-drawing/tracing between tiles.

### Phase 3: Validation & Database
- [ ] Create initial move library ("PUNCH", "KICK", "BLOCK", "PARRY").
- [ ] Connect `WordSelector` to a `ValidationService` that checks the Move Library.

### Phase 4: Combat Loop
- [ ] Implement `GameManager` to toggle between Player and Enemy turns.
- [ ] Create `CombatManager` to execute the animations and HP reduction when "Engage Word" is pressed.
- [ ] Update UI (HP bars, Turn indicator).

### Phase 5: Skills & Refinement
- [ ] **Shuffle Logic**: Implement limited board shuffles.
- [ ] **Word Log**: Record used words in the UI scroll view.
- [ ] **Sound & FX**: Add impact sounds and particle effects.

---

## 4. Technical Constraints
- **Unity Version**: 2022.3+ (Recommended for stable UI Toolkit or UGUI).
- **Input System**: New Input System (recommended for easy Touch/Mouse abstraction).
- **UI Architecture**: Model-View-Presenter (MVP) to decouple the Board data from the visual Tiles.
