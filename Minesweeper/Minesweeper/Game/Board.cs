namespace Minesweeper.Game;

internal class Board
{
    private readonly Random _random = new();

    public int Rows { get; }
    public int Columns { get; }
    public int MineCount { get; }
    public Cell[,] Cells { get; }

    /// <summary>
    /// Initializes a new board instance with the specified dimensions and number of mines.
    /// </summary>
    /// <param name="rows">The number of rows in the board.</param>
    /// <param name="columns">The number of columns in the board.</param>
    /// <param name="mineCount">The number of mines to place on the board.</param>
    public Board(int rows, int columns, int mineCount)
    {
        Rows = rows;
        Columns = columns;
        MineCount = mineCount;
        Cells = new Cell[Rows, Columns];

        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                Cells[row, column] = new Cell();
            }
        }
    }

    /// <summary>
    /// Places mines on the board and computes the adjacent mine counts, keeping the first selected cell safe.
    /// </summary>
    /// <param name="safeRow">The row index of the cell that must not contain a mine.</param>
    /// <param name="safeColumn">The column index of the cell that must not contain a mine.</param>
    public void InitializeBoard(int safeRow, int safeColumn)
    {
        PlaceMines(safeRow, safeColumn);
        CalculateAdjacentMines();
    }

    /// <summary>
    /// Determines whether the specified coordinates are inside the board boundaries.
    /// </summary>
    /// <param name="row">The zero-based row index to validate.</param>
    /// <param name="column">The zero-based column index to validate.</param>
    /// <returns><see langword="true"/> if the coordinates are valid; otherwise, <see langword="false"/>.</returns>
    public bool IsInBounds(int row, int column)
    {
        return row >= 0 && row < Rows && column >= 0 && column < Columns;
    }

    /// <summary>
    /// Reveals the specified cell and expands to neighboring empty cells when applicable.
    /// </summary>
    /// <param name="row">The zero-based row index of the cell to reveal.</param>
    /// <param name="column">The zero-based column index of the cell to reveal.</param>
    /// <returns><see langword="true"/> if the revealed cell is a mine; otherwise, <see langword="false"/>.</returns>
    public bool RevealCell(int row, int column)
    {
        if (!IsInBounds(row, column))
        {
            return false;
        }

        var cell = Cells[row, column];
        if (cell.IsRevealed || cell.IsFlagged)
        {
            return false;
        }

        cell.IsRevealed = true;

        if (cell.IsMine)
        {
            return true;
        }

        if (cell.AdjacentMines == 0)
        {
            FloodReveal(row, column);
        }

        return false;
    }

    /// <summary>
    /// Toggles the flagged state of a hidden cell.
    /// </summary>
    /// <param name="row">The zero-based row index of the cell to update.</param>
    /// <param name="column">The zero-based column index of the cell to update.</param>
    /// <returns><see langword="true"/> if the flag state changed; otherwise, <see langword="false"/>.</returns>
    public bool ToggleFlag(int row, int column)
    {
        if (!IsInBounds(row, column))
        {
            return false;
        }

        var cell = Cells[row, column];
        if (cell.IsRevealed)
        {
            return false;
        }

        cell.IsFlagged = !cell.IsFlagged;
        return true;
    }

    /// <summary>
    /// Checks whether all non-mine cells have been revealed.
    /// </summary>
    /// <returns><see langword="true"/> if the player has won; otherwise, <see langword="false"/>.</returns>
    public bool HasWon()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                var cell = Cells[row, column];
                if (!cell.IsMine && !cell.IsRevealed)
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>
    /// Reveals every mine on the board.
    /// </summary>
    public void RevealAllMines()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                if (Cells[row, column].IsMine)
                {
                    Cells[row, column].IsRevealed = true;
                }
            }
        }
    }

    /// <summary>
    /// Randomly places mines on the board while leaving the specified safe cell untouched.
    /// </summary>
    /// <param name="safeRow">The row index of the protected cell.</param>
    /// <param name="safeColumn">The column index of the protected cell.</param>
    private void PlaceMines(int safeRow, int safeColumn)
    {
        int minesPlaced = 0;

        while (minesPlaced < MineCount)
        {
            int row = _random.Next(Rows);
            int column = _random.Next(Columns);

            if ((row == safeRow && column == safeColumn) || Cells[row, column].IsMine)
            {
                continue;
            }

            Cells[row, column].IsMine = true;
            minesPlaced++;
        }
    }

    /// <summary>
    /// Calculates the number of adjacent mines for each non-mine cell.
    /// </summary>
    private void CalculateAdjacentMines()
    {
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                if (Cells[row, column].IsMine)
                {
                    continue;
                }

                int count = 0;
                foreach ((int neighborRow, int neighborColumn) in GetNeighbors(row, column))
                {
                    if (Cells[neighborRow, neighborColumn].IsMine)
                    {
                        count++;
                    }
                }

                Cells[row, column].AdjacentMines = count;
            }
        }
    }

    /// <summary>
    /// Reveals neighboring empty cells using a flood-fill traversal.
    /// </summary>
    /// <param name="startRow">The starting row index.</param>
    /// <param name="startColumn">The starting column index.</param>
    private void FloodReveal(int startRow, int startColumn)
    {
        var queue = new Queue<(int Row, int Column)>();
        queue.Enqueue((startRow, startColumn));

        while (queue.Count > 0)
        {
            (int row, int column) = queue.Dequeue();

            foreach ((int neighborRow, int neighborColumn) in GetNeighbors(row, column))
            {
                var neighborCell = Cells[neighborRow, neighborColumn];

                if (neighborCell.IsRevealed || neighborCell.IsFlagged || neighborCell.IsMine)
                {
                    continue;
                }

                neighborCell.IsRevealed = true;

                if (neighborCell.AdjacentMines == 0)
                {
                    queue.Enqueue((neighborRow, neighborColumn));
                }
            }
        }
    }

    /// <summary>
    /// Enumerates all valid neighboring cells around the specified position.
    /// </summary>
    /// <param name="row">The center cell row index.</param>
    /// <param name="column">The center cell column index.</param>
    /// <returns>A sequence of neighboring row and column pairs.</returns>
    private IEnumerable<(int Row, int Column)> GetNeighbors(int row, int column)
    {
        for (int rowOffset = -1; rowOffset <= 1; rowOffset++)
        {
            for (int columnOffset = -1; columnOffset <= 1; columnOffset++)
            {
                if (rowOffset == 0 && columnOffset == 0)
                {
                    continue;
                }

                int neighborRow = row + rowOffset;
                int neighborColumn = column + columnOffset;

                if (IsInBounds(neighborRow, neighborColumn))
                {
                    yield return (neighborRow, neighborColumn);
                }
            }
        }
    }
}
