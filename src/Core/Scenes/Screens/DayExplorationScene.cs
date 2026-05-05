using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NintendontStudios.EvilAmongUs.Core.Scenes.Screens;

public sealed class DayExplorationScene(SceneServices services) : IScene
{
    public void OnEnter()
    {
    }

    public void OnExit()
    {
    }

    public void Update(GameTime gameTime)
    {
    }

    public void Draw(GameTime gameTime)
    {
        const string screenTitle = "Day Exploration";
        var viewport = services.Game.GraphicsDevice.Viewport;
        var font = services.ScreenFont;
        var textSize = font.MeasureString(screenTitle);
        var position = new Vector2(
            (viewport.Width - textSize.X) / 2f,
            (viewport.Height - textSize.Y) / 2f);

        services.SpriteBatch.Begin();
        services.SpriteBatch.DrawString(font, screenTitle, position, Color.White);
        services.SpriteBatch.End();
    }
}
