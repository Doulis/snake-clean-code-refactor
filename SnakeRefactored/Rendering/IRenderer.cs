using SnakeRefactored.GameLogic;

namespace SnakeRefactored.Rendering;

public interface IRenderer
{
    void Render(GameState state);
    void ShowGameOver(int score);
}
