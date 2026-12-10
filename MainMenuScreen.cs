using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA
{
    public class MainMenuScreen
    {
        Texture2D playButtonTexture;
        Texture2D exitButtonTexture;

        public MainMenuScreen(Texture2D _playButtonTexture, Texture2D _exitButtonTexture)
        {
            playButtonTexture = _playButtonTexture;
            exitButtonTexture = _exitButtonTexture;
        }

        public void Draw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Begin();

            _spriteBatch.Draw(playButtonTexture, new Vector2(750, 265), Color.White);
            _spriteBatch.Draw(exitButtonTexture, new Vector2(750, 565), Color.White);

            _spriteBatch.End();
        }
    }
}
