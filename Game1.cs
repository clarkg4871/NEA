using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace NEA
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        MainMenuScreen mainMenuScreen;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.IsFullScreen = true;
            _graphics.PreferredBackBufferWidth = 1920;
            _graphics.PreferredBackBufferHeight = 1080;
            _graphics.ApplyChanges();
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            mainMenuScreen = new MainMenuScreen(Content.Load<Texture2D>("play_button"), Content.Load<Texture2D>("exit_button"));
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            CheckButtons(Mouse.GetState());

            mainMenuScreen.Update();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            mainMenuScreen.Draw(_spriteBatch);

            base.Draw(gameTime);
        }

        void CheckButtons(MouseState mouseState)
        {
            if (mainMenuScreen.playButton.IsClicked(mouseState))
            {
                ;
            }

            if (mainMenuScreen.exitButton.IsClicked(mouseState))
            {
                Exit();
            }
        }
    }
}
