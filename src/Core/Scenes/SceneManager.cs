using Microsoft.Xna.Framework;

namespace NintendontStudios.EvilAmongUs.Core.Scenes;

public sealed class SceneManager
{
    private IScene _currentScene = null!;

    public void ChangeScene(IScene nextScene)
    {
        _currentScene?.OnExit();
        _currentScene = nextScene;
        _currentScene.OnEnter();
    }

    public void Update(GameTime gameTime)
    {
        _currentScene?.Update(gameTime);
    }

    public void Draw(GameTime gameTime)
    {
        _currentScene?.Draw(gameTime);
    }
}
