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
    public class Button
    {
        Texture2D texture;
        Rectangle rect;

        // Constructor for the button class
        public Button(Texture2D _texture, Vector2 position)
        {
            texture = _texture;
            rect = new Rectangle((int)position.X, (int)position.Y, texture.Width, texture.Height);
        }


        public bool IsClicked(MouseState mouseState)
        {
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                if (rect.Contains(mouseState.Position))
                {
                    return true;
                }
            }
            return false;
        }

        // Draws the button on the screen
        public void Draw(SpriteBatch _spriteBatch)
        {
            _spriteBatch.Draw(texture, rect, Color.White);
        }
    }
}
