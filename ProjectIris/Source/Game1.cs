using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using ProjectIris.Core;
using ProjectIris.Entities;

namespace ProjectIris
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel = null!;
        private Player _player = null!;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);

            _graphics.PreferredBackBufferWidth =
                GameSettings.WindowWidth;

            _graphics.PreferredBackBufferHeight =
                GameSettings.WindowHeight;

            Content.RootDirectory = "Content";

            IsMouseVisible = true;

            Window.Title = GameSettings.GameName;
            Window.AllowUserResizing = false;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            _pixel = new Texture2D(GraphicsDevice, 1, 1);

            _pixel.SetData(new[] { Color.White });

            Vector2 playerStartPosition = new Vector2(
                GameSettings.WindowWidth / 2f,
                GameSettings.WindowHeight / 2f
            );

            _player = new Player(
                _pixel,
                playerStartPosition
            );
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            _player.Update(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(40, 80, 20));

            _spriteBatch.Begin(
                samplerState: SamplerState.PointClamp
            );

            _player.Draw(_spriteBatch);

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        protected override void UnloadContent()
        {
            _pixel.Dispose();
            _spriteBatch.Dispose();

            base.UnloadContent();
        }
    }
}
