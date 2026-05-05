using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace NintendontStudios.EvilAmongUs.Core.Scenes;

public sealed class SceneServices
{
    public SceneServices(Game game, SpriteBatch spriteBatch, SpriteFont screenFont)
    {
        Game = game;
        SpriteBatch = spriteBatch;
        ScreenFont = screenFont;
    }

    public Game Game { get; }
    public SpriteBatch SpriteBatch { get; }
    public SpriteFont ScreenFont { get; }
}
