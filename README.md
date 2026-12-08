# Rewind Step

A minimalist 1-day puzzle game built in **Unity (WebGL)** where the player moves backward toward **Start** using **Undo** while managing shifting **Toggle Tiles** and a limited Undo charge.

[![Play on itch.io](https://img.shields.io/badge/Play%20on-itch.io-FA5C5C?style=for-the-badge&logo=itch.io&logoColor=white)](https://roperso.itch.io/rewind-step)

**Playable WebGL Build:** [https://roperso.itch.io/rewind-step](https://roperso.itch.io/rewind-step)

---

## Gameplay & Mechanics

- **Reverse Deduction:** Instead of moving forward from start to finish, you step backward toward **Start** using **Undo**.
- **Toggle Tiles:** Every **Undo** consumes 1 Undo charge and flips **Toggle Tiles** between active and inactive/hazardous states.
- **Win Condition:** Reach **Start** within your available Undo charges without landing on an inactive/hazardous tile.
- **Lose Condition:** Run out of Undo charges before reaching **Start**, or step backward onto an inactive/hazardous tile.

---

## Controls

| Action | Input |
| :--- | :--- |
| **Undo** | `Z` or click **Undo** button |
| **Restart Level** | `R` or click **Restart** button |

---

## Technical Highlights (Unity & C#)

- **State History Stack (`Stack<T>`):** Captures and restores game states (`GameStateSnapshot`) cleanly via `UndoManager`.
- **Data-Driven Levels (`ScriptableObject`):** Level layouts, initial tile states, and Undo limits are configured through `LevelData` assets.
- **Modular Grid & UI Separation:** Handled across `GridManager` and `UIManager` with `Restart` resetting player position, history, Undo charges, and tile states to their initial configuration.
- **WebGL Deployment:** Built in Unity for browser play and published on itch.io.

---

## Project Context

Created as a 1-day portfolio mini-game to prototype state-snapshot history mechanics, reverse-puzzle rules, and browser WebGL publishing.
