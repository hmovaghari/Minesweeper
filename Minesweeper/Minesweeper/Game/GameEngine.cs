namespace Minesweeper.Game;

internal class GameEngine
{
    private Board _board = null!;
    private bool _isFirstMove;

    /// <summary>
    /// Runs the full game loop, including difficulty selection and replay handling.
    /// </summary>
    public void Run()
    {
        bool keepPlaying = true;

        while (keepPlaying)
        {
            DifficultyLevel level = AskDifficulty();
            ShowTitle();
            StartNewGame(level);
            keepPlaying = PlayCurrentGame();
        }

        Console.WriteLine();
        Console.WriteLine("👋 Thanks for playing Minesweeper!");
        Thread.Sleep(2000);
    }

    /// <summary>
    /// Restores the console colors to their default gameplay values.
    /// </summary>
    private void ResetColor()
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.BackgroundColor = ConsoleColor.Black;
    }

    /// <summary>
    /// Clears the console and displays the game title banner.
    /// </summary>
    private void ShowTitle()
    {
        ResetColor();
        Console.Clear();
        Console.WriteLine();
        Console.WriteLine("=== Minesweeper by HMovaghari ===");
        Console.WriteLine();
    }

    /// <summary>
    /// Prompts the player to choose a difficulty level.
    /// </summary>
    /// <returns>The selected <see cref="DifficultyLevel"/>.</returns>
    private DifficultyLevel AskDifficulty()
    {
        while (true)
        {
            ShowTitle();
            Console.WriteLine("Select difficulty:");
            Console.WriteLine("  1) Easy   (9x9, 10 mines)");
            Console.WriteLine("  2) Medium (16x16, 40 mines)");
            Console.WriteLine("  3) Hard   (16x30, 99 mines)");
            Console.Write("Your choice: ");

            var input = Console.ReadKey(true).Key;

            switch (input)
            {
                case ConsoleKey.NumPad1:
                case ConsoleKey.D1:
                    return DifficultyLevel.Easy;

                case ConsoleKey.NumPad2:
                case ConsoleKey.D2:
                    return DifficultyLevel.Medium;

                case ConsoleKey.NumPad3:
                case ConsoleKey.D3:
                    return DifficultyLevel.Hard;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Invalid choice. Please enter 1, 2, or 3.");
            Thread.Sleep(1000);
        }
    }

    /// <summary>
    /// Creates and prepares a new board for the selected difficulty.
    /// </summary>
    /// <param name="level">The chosen difficulty level.</param>
    private void StartNewGame(DifficultyLevel level)
    {
        (int rows, int columns, int mines) = Difficulty.GetSettings(level);
        _board = new Board(rows, columns, mines);
        _isFirstMove = true;
    }

    /// <summary>
    /// Processes player input until the current game ends or the player quits.
    /// </summary>
    /// <returns><see langword="true"/> to start another game; otherwise, <see langword="false"/>.</returns>
    private bool PlayCurrentGame()
    {
        bool gameOver = false;

        while (!gameOver)
        {
            ShowTitle();
            PrintBoard(showMines: false);
            ResetColor();
            Console.Write("Enter command (R row col [Reveal a cell], F row col [Flag/Unflag a cell] or Q [Quit current game]): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Please enter a command.");
                Thread.Sleep(1000);
                continue;
            }

            string[] parts = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string action = parts[0].ToUpperInvariant();

            if (action == "Q")
            {
                Console.WriteLine("Current game ended.");
                return AskReplay();
            }

            if (parts.Length != 3 || !int.TryParse(parts[1], out int row) || !int.TryParse(parts[2], out int column))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Invalid format. Use: R row col OR F row col (zero-based indices).");
                Thread.Sleep(1000);
                continue;
            }

            --row;
            --column;

            if (!_board.IsInBounds(row, column))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Coordinates are out of range.");
                Thread.Sleep(1000);
                continue;
            }

            if (action == "R")
            {
                if (_isFirstMove)
                {
                    _board.InitializeBoard(row, column);
                    _isFirstMove = false;
                }

                bool hitMine = _board.RevealCell(row, column);
                if (hitMine)
                {
                    _board.RevealAllMines();
                    ShowTitle();
                    PrintBoard(showMines: true);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("😵 Boom! You hit a mine. Game over.");
                    return AskReplay();
                }

                if (_board.HasWon())
                {
                    ShowTitle();
                    PrintBoard(showMines: true);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("😍 Congratulations! You cleared the board.");
                    return AskReplay();
                }
            }
            else if (action == "F")
            {
                bool changed = _board.ToggleFlag(row, column);
                if (!changed)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("Cannot flag this cell.");
                    Thread.Sleep(1000);
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("Unknown command. Use R, F, or Q.");
                Thread.Sleep(1000);
            }
        }

        return AskReplay();
    }

    /// <summary>
    /// Asks the player whether they want to start another game.
    /// </summary>
    /// <returns><see langword="true"/> if the player wants to replay; otherwise, <see langword="false"/>.</returns>
    private bool AskReplay()
    {
        while (true)
        {
            ResetColor();
            Console.Write("Play again? (Y/N): ");
            var answer = Console.ReadKey(true).Key;

            if (answer == ConsoleKey.Y)
            {
                Console.WriteLine();
                return true;
            }

            if (answer == ConsoleKey.N)
            {
                return false;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Please enter Y or N.");
            Thread.Sleep(1000);
            ShowTitle();
        }
    }

    /// <summary>
    /// Renders the current board state to the console.
    /// </summary>
    /// <param name="showMines">A value indicating whether mines should be visible.</param>
    private void PrintBoard(bool showMines)
    {
        ResetColor();
        Console.WriteLine();
        Console.Write("     ");
        for (int column = 0; column < _board.Columns; column++)
        {
            if (column == 9)
            {
                Console.Write(" ");
            }
            Console.Write($"{column + 1, 2} ");
        }
        Console.WriteLine();

        for (int row = 0; row < _board.Rows; row++)
        {
            ResetColor();
            Console.Write($"{row + 1, 2} | ");
            for (int column = 0; column < _board.Columns; column++)
            {
                Cell cell = _board.Cells[row, column];
                var symbolAndCollor = GetCellSymbol(cell, showMines);
                Console.ForegroundColor = symbolAndCollor.Item2;
                Console.Write($" {symbolAndCollor.Item1} ");
            }
            Console.WriteLine();
        }

        Console.WriteLine();
    }

    /// <summary>
    /// Resolves the display symbol and color for a cell based on its current state.
    /// </summary>
    /// <param name="cell">The cell to render.</param>
    /// <param name="showMines">A value indicating whether mines should be shown regardless of reveal state.</param>
    /// <returns>A tuple containing the display character and its console color.</returns>
    private static (char, ConsoleColor) GetCellSymbol(Cell cell, bool showMines)
    {
        if (cell.IsFlagged && !showMines)
        {
            return ('F', ConsoleColor.Yellow);
        }

        if (!cell.IsRevealed && !showMines)
        {
            return ('#', ConsoleColor.DarkGray);
        }

        if (cell.IsMine)
        {
            return ('*', ConsoleColor.Red);
        }

        return cell.AdjacentMines == 0 ? ('.', ConsoleColor.Blue) : (cell.AdjacentMines.ToString()[0], ConsoleColor.DarkCyan);
    }
}
