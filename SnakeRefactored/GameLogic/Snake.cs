namespace SnakeRefactored.GameLogic;

public sealed class Snake
{
    private readonly List<Position> _body = new();

    public Snake(Position startPosition, Direction startDirection)
    {
        Head = startPosition;
        Direction = startDirection;
    }

    public Position Head { get; private set; }
    public Direction Direction { get; private set; }
    public IReadOnlyCollection<Position> Body => _body;

    public void ChangeDirection(Direction newDirection)
    {
        if (IsOppositeDirection(newDirection))
        {
            return;
        }

        Direction = newDirection;
    }

    public void Move(int maxBodyLength)
    {
        _body.Add(Head);
        Head = Head.Move(Direction);

        while (_body.Count > maxBodyLength)
        {
            _body.RemoveAt(0);
        }
    }

    public bool CollidesWithItself()
    {
        return _body.Contains(Head);
    }

    private bool IsOppositeDirection(Direction newDirection)
    {
        return Direction == Direction.Up && newDirection == Direction.Down
            || Direction == Direction.Down && newDirection == Direction.Up
            || Direction == Direction.Left && newDirection == Direction.Right
            || Direction == Direction.Right && newDirection == Direction.Left;
    }
}
