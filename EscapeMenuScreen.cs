using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA
{
    public class EscapeMenuScreen
    {
        public Button exitButton;
        public Button resumeButton;

        public EscapeMenuScreen(Texture2D resumeButtonTexture, Texture2D exitButtonTexture)
        {
            resumeButton = new Button(resumeButtonTexture, new Vector2(660, 265));
            exitButton = new Button(exitButtonTexture, new Vector2(750, 565));
        }

        public void Update()
        {

        }

        public void Draw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Begin();

            exitButton.Draw(_spriteBatch);
            resumeButton.Draw(_spriteBatch);

            _spriteBatch.End();
        }
    }
}
