using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace NEA
{
    public class GameScreen
    {
        class Player
        {
            Texture2D texture;
            Rectangle rect;
            int moveSpeed;

            public Player(Texture2D _texture)
            {
                texture = _texture;
                rect = new Rectangle(0, 0, texture.Width, texture.Height);
                moveSpeed = 4;
            }

            public void Update(KeyboardState keyboardState)
            {
                Move(keyboardState);
            }

            public void Draw(SpriteBatch _spriteBatch)
            {
                _spriteBatch.Draw(texture, rect, Color.White);
            }

            void Move(KeyboardState keyboardState)
            {
                if (keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up))
                {
                    rect.Y -= moveSpeed;
                }
                if (keyboardState.IsKeyDown(Keys.S) || keyboardState.IsKeyDown(Keys.Down))
                {
                    rect.Y += moveSpeed;
                }
                if (keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left))
                {
                    rect.X -= moveSpeed;
                }
                if (keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right))
                {
                    rect.X += moveSpeed;
                }

                if (rect.X < 0)
                {
                    rect.X = 0;
                }
                else if (rect.X > (1920 - rect.Width))
                {
                    rect.X = 1920 - rect.Width;
                }
                if (rect.Y < 0)
                {
                    rect.Y = 0;
                }
                else if (rect.Y > (1080 - rect.Height))
                {
                    rect.Y = 1080 - rect.Height;
                }
            }
        }

        Player player;
        
        Texture2D bulletTexture;
        Texture2D handgunTexture;
        Texture2D katanaTexture;

        Texture2D chatGPTTexture;
        Texture2D claudeTexture;
        Texture2D copilotTexture;
        Texture2D geminiTexture;

        public GameScreen(ContentManager Content)
        {
            player = new Player(Content.Load<Texture2D>("clippy_logo"));

            bulletTexture = Content.Load<Texture2D>("1062ml-Clear-glass-Mayo-jar-with-gold-lid-");
            handgunTexture = Content.Load<Texture2D>("handgun_texture");
            katanaTexture = Content.Load<Texture2D>("katana_texture");

            chatGPTTexture = Content.Load<Texture2D>("chatgpt_logo");
            claudeTexture = Content.Load<Texture2D>("claude_logo");
            copilotTexture = Content.Load<Texture2D>("copilot_logo");
            geminiTexture = Content.Load<Texture2D>("gemini_logo");
        }

        public void Update(KeyboardState keyboardState)
        {
            player.Update(keyboardState);
        }

        public void Draw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Begin();

            player.Draw(_spriteBatch);

            _spriteBatch.End();
        }
    }
}
