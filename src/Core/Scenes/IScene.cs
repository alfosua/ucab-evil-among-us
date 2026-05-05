using Microsoft.Xna.Framework;

namespace NintendontStudios.EvilAmongUs.Core.Scenes;

public interface IScene
{
    void OnEnter();
    void OnExit();
    void Update(GameTime gameTime);
    void Draw(GameTime gameTime);
}
