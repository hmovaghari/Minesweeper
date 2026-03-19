  # Minesweeper (C#)

  A classic **Minesweeper** game implemented in **C#**, featuring multiple difficulty levels and customizable board sizes.

  ## 🎮 Features

  - Built with C#
  - Classic Minesweeper gameplay
  - Multiple predefined difficulty levels:
    - **Easy**
    - **Medium**
    - **Hard**
  - Different board sizes based on difficulty
  - Random mine generation
  - Cell reveal and flood-fill behavior for empty areas
  - Flag/unflag functionality for suspected mines
  - Win/lose detection
  - Replay support

  ## 🧩 Difficulty Levels

  You can tune these values as needed:

  | Level  | Board Size | Mines |
  |--------|------------|-------|
  | Easy   | 9 x 9      | 10    |
  | Medium | 16 x 16    | 40    |
  | Hard   | 30 x 16    | 99    |

  > These settings follow common Minesweeper defaults, but you can customize them in the code.

  ## 🛠️ Project Structure (Suggested)

  ```text
  Minesweeper/
  ├── Minesweeper/
  |   ├── Program.cs
  |   └── Game/
  │       ├── GameEngine.cs
  │       ├── Board.cs
  │       ├── Cell.cs
  │       └── Difficulty.cs
  └── README.md

  ## ▶️ How to Run

  1. Make sure you have .NET SDK installed (version 6 or later recommended).
  2. Clone or download this repository.
  3. Open a terminal in the project folder.
  4. Run:

  dotnet run

  ## 🕹️ Gameplay Rules

  - Reveal cells to find all safe spots.
  - Numbers show how many mines are adjacent to that cell.
  - Place a flag on cells you believe contain mines.
  - Revealing a mine ends the game.
  - Reveal all non-mine cells to win.

  ## 📌 Controls (Example)

  Depending on your implementation (console or GUI), controls may vary.
  For a console version, a common format could be:

  - R row col → Reveal cell at (row, col)
  - F row col → Toggle flag at (row, col)

  Example:

  R 3 5
  F 2 7

  ## 🚀 Future Improvements

  - Timer and high score system
  - First-click safety (never lose on first move)
  - Custom difficulty (user-defined rows, columns, mines)
  - Save/load game state
  - GUI version with Windows Forms or WPF

  ## 📄 License

  This project is open-source and available under the MIT License (or your preferred license).