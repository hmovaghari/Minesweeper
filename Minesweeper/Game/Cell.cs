namespace Minesweeper.Game;

/// <summary>
/// Represents a single cell on the Minesweeper board.
/// </summary>
internal class Cell
{
    /// <summary>
    /// Gets or sets a value indicating whether this cell contains a mine.
    /// </summary>
    public bool IsMine { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this cell has been revealed.
    /// </summary>
    public bool IsRevealed { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether this cell is currently flagged by the player.
    /// </summary>
    public bool IsFlagged { get; set; }

    /// <summary>
    /// Gets or sets the number of mines adjacent to this cell.
    /// </summary>
    public int AdjacentMines { get; set; }
}
