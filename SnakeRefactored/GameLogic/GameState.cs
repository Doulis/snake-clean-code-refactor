namespace SnakeRefactored.GameLogic;

public sealed class GameState
{
    public GameState(
        int width,
        int height,
        Position snakeHead,
        IReadOnlyCollection<Position> snakeBody,
        Position food,
        int score,
        bool isGameOver)
    {
        Width = width;
        Height = height;
        SnakeHead = snakeHead;
        SnakeBody = snakeBody;
        Food = food;
        Score = score;
        IsGameOver = isGameOver;
    }

    public int Width { get; }
    public int Height { get; }
    public Position SnakeHead { get; }
    public IReadOnlyCollection<Position> SnakeBody { get; }
    public Position Food { get; }
    public int Score { get; }
    public bool IsGameOver { get; }
}
