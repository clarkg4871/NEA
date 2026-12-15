using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Input;

namespace NEA
{
    public class MainMenuScreen
    {
        Button playButton;
        Button exitButton;

        public MainMenuScreen(Texture2D playButtonTexture, Texture2D exitButtonTexture)
        {
            playButton = new Button(playButtonTexture, new Vector2(750, 265));
            exitButton = new Button(exitButtonTexture, new Vector2(750, 565));
        }

        public void Update(MouseState mouseState)
        {
            if (playButton.IsClicked(mouseState))
            {
                ;
            }
            if (exitButton.IsClicked(mouseState))
            {
                ;
            }
        }

        public void Draw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Begin();

            playButton.Draw(_spriteBatch);
            exitButton.Draw(_spriteBatch);

            _spriteBatch.End();
        }
    }
}
