using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using NintendontStudios.EvilAmongUs.Core.Scenes;
using NintendontStudios.EvilAmongUs.Core.Scenes.Screens;

namespace NintendontStudios.EvilAmongUs.Core;

public class MainGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private SpriteFont _screenFont = null!;
    private SceneManager _sceneManager = null!;
    private SceneServices _sceneServices = null!;
    private KeyboardState _previousKeyboardState;

    public MainGame()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _screenFont = Content.Load<SpriteFont>("Fonts/ScreenFont");

        _sceneServices = new SceneServices(this, _spriteBatch, _screenFont);
        _sceneManager = new SceneManager();
        _sceneManager.ChangeScene(new IntroScene(_sceneServices));
    }

    protected override void Update(GameTime gameTime)
    {
        var keyboardState = Keyboard.GetState();

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || IsNewKeyPress(keyboardState, Keys.Escape))
        {
            Exit();
            return;
        }

        HandleGlobalSceneShortcuts(keyboardState);
        _sceneManager.Update(gameTime);

        _previousKeyboardState = keyboardState;
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);
        _sceneManager.Draw(gameTime);
        base.Draw(gameTime);
    }

    private void HandleGlobalSceneShortcuts(KeyboardState keyboardState)
    {
        if (IsNewKeyPress(keyboardState, Keys.I))
        {
            _sceneManager.ChangeScene(new IntroScene(_sceneServices));
        }
        else if (IsNewKeyPress(keyboardState, Keys.M))
        {
            _sceneManager.ChangeScene(new MainMenuScene(_sceneServices));
        }
        else if (IsNewKeyPress(keyboardState, Keys.D))
        {
            _sceneManager.ChangeScene(new DayExplorationScene(_sceneServices));
        }
        else if (IsNewKeyPress(keyboardState, Keys.D1) || IsNewKeyPress(keyboardState, Keys.NumPad1))
        {
            _sceneManager.ChangeScene(new Night1Scene(_sceneServices));
        }
        else if (IsNewKeyPress(keyboardState, Keys.D2) || IsNewKeyPress(keyboardState, Keys.NumPad2))
        {
            _sceneManager.ChangeScene(new Night2Scene(_sceneServices));
        }
        else if (IsNewKeyPress(keyboardState, Keys.D3) || IsNewKeyPress(keyboardState, Keys.NumPad3))
        {
            _sceneManager.ChangeScene(new Night3Scene(_sceneServices));
        }
        else if (IsNewKeyPress(keyboardState, Keys.D4) || IsNewKeyPress(keyboardState, Keys.NumPad4))
        {
            _sceneManager.ChangeScene(new Night4Scene(_sceneServices));
        }
        else if (IsNewKeyPress(keyboardState, Keys.D5) || IsNewKeyPress(keyboardState, Keys.NumPad5))
        {
            _sceneManager.ChangeScene(new Night5Scene(_sceneServices));
        }
    }

    private bool IsNewKeyPress(KeyboardState keyboardState, Keys key)
    {
        return keyboardState.IsKeyDown(key) && !_previousKeyboardState.IsKeyDown(key);
    }
}
