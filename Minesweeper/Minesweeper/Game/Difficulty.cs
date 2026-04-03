namespace Minesweeper.Game;

internal enum DifficultyLevel
{
    Easy = 1,
    Medium = 2,
    Hard = 3,
}

internal static class Difficulty
{
    /// <summary>
    /// Returns the board dimensions and mine count for the specified difficulty level.
    /// </summary>
    /// <param name="level">The difficulty level to resolve.</param>
    /// <returns>A tuple containing the number of rows, columns, and mines.</returns>
    public static (int Rows, int Columns, int Mines) GetSettings(DifficultyLevel level)
    {
        return level switch
        {
            DifficultyLevel.Easy => (9, 9, 10),
            DifficultyLevel.Medium => (16, 16, 40),
            DifficultyLevel.Hard => (16, 30, 99),
            _ => (9, 9, 10),
        };
    }
}
