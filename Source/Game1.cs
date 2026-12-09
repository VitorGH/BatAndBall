using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace BatAndBall;

public class Game1 : Microsoft.Xna.Framework.Game
{
    private const float BatSpeed = 400f;
    private const float BallSpeed = 300f;

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _batTexture;
    private Texture2D _ballTexture;
    private SpriteFont _scoreFont;
    private SoundEffect _hitSound;

    private Vector2 _leftBat;
    private Vector2 _rightBat;
    private Vector2 _ballPosition;
    private Vector2 _ballVelocity;
    private int _leftScore;
    private int _rightScore;
    private string winner;
    private bool paused;
    private const int MaxPoints = 5;
    

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _batTexture = Content.Load<Texture2D>("bat");
        _ballTexture = Content.Load<Texture2D>("ball");
        _scoreFont = Content.Load<SpriteFont>("Fonts/Score");
        _hitSound = Content.Load<SoundEffect>("hit");

        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        float batY = (screen.Height - _batTexture.Height) / 2f;
        _leftBat = new Vector2(20, batY);
        _rightBat = new Vector2(screen.Width - 20 - _batTexture.Width, batY);

        ResetBall(1);
    }

    protected override void Update(GameTime gameTime)
    {
#if !__IOS__
        // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
        // (iOS does not allow programmatically closing an app.)
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();
#endif

        KeyboardState keyboard = Keyboard.GetState();
        float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Rectangle screen = GraphicsDevice.Viewport.Bounds;

        if (paused)
        {

            if (keyboard.IsKeyDown(Keys.R) && winner != null) {
                RestartGame();
            }

            return;
        }

        _leftBat.Y += GetDirection(keyboard, Keys.W, Keys.S) * BatSpeed * elapsed;
        _rightBat.Y += GetDirection(keyboard, Keys.Up, Keys.Down) * BatSpeed * elapsed;
        _leftBat.Y = MathHelper.Clamp(_leftBat.Y, 0, screen.Height - _batTexture.Height);
        _rightBat.Y = MathHelper.Clamp(_rightBat.Y, 0, screen.Height - _batTexture.Height);

        _ballPosition += _ballVelocity * elapsed;

        if ((_ballPosition.Y < 0 && _ballVelocity.Y < 0) ||
            (_ballPosition.Y > screen.Height - _ballTexture.Height && _ballVelocity.Y > 0))
        {
            _ballVelocity.Y = -_ballVelocity.Y;
            _hitSound.Play(0.5f, -0.5f, 0f);
        }

        if (_ballVelocity.X < 0 && GetBounds(_ballPosition, _ballTexture).Intersects(GetBounds(_leftBat, _batTexture)))
        {
            HitBall(_leftBat);
        }
        else if (_ballVelocity.X > 0 && GetBounds(_ballPosition, _ballTexture).Intersects(GetBounds(_rightBat, _batTexture)))
        {
            HitBall(_rightBat);
        }

        if (_ballPosition.X < -_ballTexture.Width)
        {
            _rightScore++;
            ResetBall(-1);
            CheckWinner(_rightScore, 'r');
        }
        else if (_ballPosition.X > screen.Width)
        {
            _leftScore++;
            ResetBall(1);
            CheckWinner(_leftScore, 'l');
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();

        int middle = GraphicsDevice.Viewport.Width / 2;
        for (int y = 5; y < GraphicsDevice.Viewport.Height; y += 20)
        {
            _spriteBatch.Draw(_ballTexture, new Rectangle(middle - 4, y, 8, 8), Color.White * 0.2f);
        }

        _spriteBatch.Draw(_batTexture, _leftBat, Color.White);
        _spriteBatch.Draw(_batTexture, _rightBat, Color.White);
        _spriteBatch.Draw(_ballTexture, _ballPosition, Color.White);

        string score = $"{_leftScore}    {_rightScore}";
        Vector2 scoreSize = _scoreFont.MeasureString(score);
        Vector2 scorePosition = new Vector2((GraphicsDevice.Viewport.Width - scoreSize.X) / 2, 20);
        _spriteBatch.DrawString(_scoreFont, score, scorePosition, Color.White);

        if (!winner.IsWhiteSpace())
        {
            Vector2 winnerTextSize = _scoreFont.MeasureString(winner);
            Vector2 winnerTextPos = new Vector2((GraphicsDevice.Viewport.Width - winnerTextSize.X) / 2, GraphicsDevice.Viewport.Height / 2);
            _spriteBatch.DrawString(_scoreFont, winner, winnerTextPos, Color.White);
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private static float GetDirection(KeyboardState keyboard, Keys up, Keys down)
    {
        if (keyboard.IsKeyDown(up))
        {
            return -1;
        }

        if (keyboard.IsKeyDown(down))
        {
            return 1;
        }

        return 0;
    }

    private void ResetBall(int direction)
    {
        Rectangle screen = GraphicsDevice.Viewport.Bounds;
        _ballPosition = new Vector2(screen.Width - _ballTexture.Width, screen.Height - _ballTexture.Height) / 2f;

        float verticalSpeed = (Random.Shared.NextSingle() - 0.5f) * BallSpeed;
        _ballVelocity = new Vector2(direction * BallSpeed, verticalSpeed);
        _hitSound.Play(1f, -1f, 0f);
    }

    private static Rectangle GetBounds(Vector2 position, Texture2D texture)
    {
        return new Rectangle((int)position.X, (int)position.Y, texture.Width, texture.Height);
    }

    private void HitBall(Vector2 bat)
    {
        _ballVelocity.X = -_ballVelocity.X * 1.05f;

        float ballCenter = _ballPosition.Y + _ballTexture.Height / 2f;
        float batCenter = bat.Y + _batTexture.Height / 2f;
        _ballVelocity.Y = (ballCenter - batCenter) * 6f;
        _hitSound.Play();
    }

    private void CheckWinner(int points, char side)
    {
        if (points < MaxPoints) return;

        winner = side == 'r' ? "right" : "left";
        winner = "The winner is: " + winner + "\nPress R to restart";

        _rightScore = 0;
        _leftScore = 0;
        paused = true;
    }

    private void RestartGame()
    {
        _hitSound.Play(1f, 2f, 0f);
        paused = false;
        winner = "";
    }
}
