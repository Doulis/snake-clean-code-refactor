namespace SnakeRefactored.GameLogic;

public sealed class SnakeGame
{
    private const int InitialSnakeLength = 5;

    private readonly Random _random = new();
    private readonly Snake _snake;

    private Position _food;

    public SnakeGame(int width, int height)
    {
        Width = width;
        Height = height;

        var startPosition = new Position(width / 2, height / 2);
        _snake = new Snake(startPosition, Direction.Right);
        _food = GenerateFood();
    }

    public int Width { get; }
    public int Height { get; }
    public int Score { get; private set; } = InitialSnakeLength;
    public bool IsGameOver { get; private set; }
    public Direction CurrentDirection => _snake.Direction;

    public GameState CurrentState => new(
        Width,
        Height,
        _snake.Head,
        _snake.Body,
        _food,
        Score,
        IsGameOver);

    public void ChangeDirection(Direction direction)
    {
        _snake.ChangeDirection(direction);
    }

    public void Update()
    {
        _snake.Move(Score);

        if (IsFoodEaten())
        {
            Score++;
            _food = GenerateFood();
        }

        IsGameOver = IsWallCollision() || _snake.CollidesWithItself();
    }

    private bool IsFoodEaten()
    {
        return _snake.Head == _food;
    }

    private bool IsWallCollision()
    {
        return _snake.Head.X <= 0
            || _snake.Head.X >= Width - 1
            || _snake.Head.Y <= 0
            || _snake.Head.Y >= Height - 1;
    }

    private Position GenerateFood()
    {
        Position food;

        do
        {
            food = new Position(
                _random.Next(1, Width - 1),
                _random.Next(1, Height - 1));
        }
        while (food == _snake.Head || _snake.Body.Contains(food));

        return food;
    }
}
