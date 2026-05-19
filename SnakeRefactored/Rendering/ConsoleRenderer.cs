using SnakeRefactored.GameLogic;

namespace SnakeRefactored.Rendering;

public sealed class ConsoleRenderer : IRenderer
{
    private const char PixelSymbol = '■';

    public void Render(GameState state)
    {
        Console.Clear();

        DrawBorder(state.Width, state.Height);
        DrawFood(state.Food);
        DrawSnakeBody(state.SnakeBody);
        DrawSnakeHead(state.SnakeHead);
    }

    public void ShowGameOver(int score)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.SetCursorPosition(6, 8);
        Console.WriteLine($"Game over, Score: {score}");
    }

    private static void DrawBorder(int width, int height)
    {
        Console.ForegroundColor = ConsoleColor.White;

        for (int x = 0; x < width; x++)
        {
            DrawPixel(new Position(x, 0));
            DrawPixel(new Position(x, height - 1));
        }

        for (int y = 0; y < height; y++)
        {
            DrawPixel(new Position(0, y));
            DrawPixel(new Position(width - 1, y));
        }
    }

    private static void DrawSnakeHead(Position position)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        DrawPixel(position);
    }

    private static void DrawSnakeBody(IEnumerable<Position> body)
    {
        Console.ForegroundColor = ConsoleColor.Green;

        foreach (Position bodyPart in body)
        {
            DrawPixel(bodyPart);
        }
    }

    private static void DrawFood(Position position)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        DrawPixel(position);
    }

    private static void DrawPixel(Position position)
    {
        Console.SetCursorPosition(position.X, position.Y);
        Console.Write(PixelSymbol);
    }
}
