using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ProjectIris.Core;

namespace ProjectIris.Entities
{
    public class Player
    {
        private readonly Texture2D _texture;
        public Vector2 Position { get; private set; }
        public float Rotation { get; private set; }
        public float Speed { get; private set; }

        public Player(Texture2D texture, Vector2 initialPosition)
        {
            _texture = texture;
            Position = initialPosition;
            Rotation = 0f;
            Speed = GameSettings.PlayerSpeed;
        }

        public void Update(GameTime gameTime)
        {
            HandleMovement(gameTime);
            HandleRotation();
            ClampPosition();
        }

        private void HandleMovement(GameTime gameTime)
        {
            Vector2 movement = Vector2.Zero;
            if (Keyboard.GetState().IsKeyDown(Keys.W))
                movement.Y -= 1;
            if (Keyboard.GetState().IsKeyDown(Keys.S))
                movement.Y += 1;
            if (Keyboard.GetState().IsKeyDown(Keys.A))
                movement.X -= 1;
            if (Keyboard.GetState().IsKeyDown(Keys.D))
                movement.X += 1;
            if (movement != Vector2.Zero)
                movement.Normalize();
                
            Position += movement * Speed * (float)gameTime.ElapsedGameTime.TotalSeconds;  
        }

        private void HandleRotation()
        {
            MouseState mouse = Mouse.GetState();

            Vector2 mousePosition = new Vector2(
                mouse.X,
                mouse.Y
            );

            Vector2 movement = mousePosition - Position;
            if (movement != Vector2.Zero)
            {
                Rotation = System.MathF.Atan2(
                    movement.Y, 
                    movement.X
                );
            }
        }

        private void ClampPosition()
        {
            float margin = GameSettings.PlayerSize;
            Position = new Vector2(
                MathHelper.Clamp(Position.X, margin, GameSettings.WindowWidth - margin),
                MathHelper.Clamp(Position.Y, margin, GameSettings.WindowHeight - margin)
            );
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Vector2 origin = new Vector2(0.5f, 0.5f);

            spriteBatch.Draw(
                _texture,
                Position,
                null,
                Color.DarkBlue,
                Rotation,
                origin,
                new Vector2(
                    GameSettings.PlayerSize,
                    GameSettings.PlayerSize
                ),
                SpriteEffects.None,
                0f
            );

            Vector2 facingDirection = new Vector2(
                System.MathF.Cos(Rotation),
                System.MathF.Sin(Rotation)
            );  

            Vector2 barrelPosition =
                Position + facingDirection * 16f;

            spriteBatch.Draw(
                _texture,
                barrelPosition,
                null,
                Color.DarkGray,
                Rotation,
                origin,
                new Vector2(32f, 6f),
                SpriteEffects.None,
                0f
            );
        }
    }
}
