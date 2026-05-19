using System.Diagnostics;
using SnakeRefactored.GameLogic;

namespace SnakeRefactored.Input;

public sealed class ConsoleInputReader : IInputReader
{
    public Direction ReadDirection(Direction currentDirection, int timeoutInMilliseconds)
    {
        var stopwatch = Stopwatch.StartNew();

        while (stopwatch.ElapsedMilliseconds < timeoutInMilliseconds)
        {
            if (!Console.KeyAvailable)
            {
                continue;
            }

            ConsoleKey key = Console.ReadKey(true).Key;

            Direction? requestedDirection = key switch
            {
                ConsoleKey.UpArrow => Direction.Up,
                ConsoleKey.DownArrow => Direction.Down,
                ConsoleKey.LeftArrow => Direction.Left,
                ConsoleKey.RightArrow => Direction.Right,
                _ => null
            };

            if (requestedDirection.HasValue)
            {
                return requestedDirection.Value;
            }
        }

        return currentDirection;
    }
}
