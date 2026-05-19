using SnakeRefactored.GameLogic;

namespace SnakeRefactored.Input;

public interface IInputReader
{
    Direction ReadDirection(Direction currentDirection, int timeoutInMilliseconds);
}
