using SnakeRefactored.GameLogic;
using SnakeRefactored.Input;
using SnakeRefactored.Rendering;

namespace SnakeRefactored;

internal static class Program
{
    private static void Main()
    {
        const int boardWidth = 32;
        const int boardHeight = 16;
        const int gameSpeedInMilliseconds = 500;

        var game = new SnakeGame(boardWidth, boardHeight);
        var renderer = new ConsoleRenderer();
        var inputReader = new ConsoleInputReader();

        Console.CursorVisible = false;
        Console.WindowWidth = boardWidth;
        Console.WindowHeight = boardHeight;

        while (!game.IsGameOver)
        {
            renderer.Render(game.CurrentState);

            Direction requestedDirection = inputReader.ReadDirection(
                game.CurrentDirection,
                gameSpeedInMilliseconds);

            game.ChangeDirection(requestedDirection);
            game.Update();
        }

        renderer.Render(game.CurrentState);
        renderer.ShowGameOver(game.Score);
        Console.ReadKey(true);
    }
}
