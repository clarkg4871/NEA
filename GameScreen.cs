using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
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

            public Player(Texture2D _texture)
            {
                texture = _texture;
                rect = new Rectangle(0, 0, texture.Width, texture.Height);
            }

            public void Draw(SpriteBatch _spriteBatch)
            {
                _spriteBatch.Draw(texture, rect, Color.White);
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

        public void Update()
        {

        }

        public void Draw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Begin();
            


            _spriteBatch.End();
        }
    }
}
