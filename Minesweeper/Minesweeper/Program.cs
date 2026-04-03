using Minesweeper.Game;

namespace Minesweeper;

internal class Program
{
    /// <summary>
    /// Starts the Minesweeper application.
    /// </summary>
    /// <param name="args">The command-line arguments passed to the application. not used in this application.</param>
    private static void Main(string[] args)
    {
        var gameEngine = new GameEngine();
        gameEngine.Run();
    }
}
