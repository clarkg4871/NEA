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

        string currentScreen;
        MainMenuScreen mainMenuScreen;
        GameScreen gameScreen;
        EscapeMenuScreen escapeMenuScreen;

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

            currentScreen = "escapeMenuScreen";
            mainMenuScreen = new MainMenuScreen(Content.Load<Texture2D>("play_button"), Content.Load<Texture2D>("exit_button"));
            gameScreen = new GameScreen(Content);
            escapeMenuScreen = new EscapeMenuScreen(Content.Load<Texture2D>("resume_button"), Content.Load<Texture2D>("exit_button"));
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            CheckButtons(Mouse.GetState());

            switch (currentScreen)
            {
                case "mainMenuScreen":
                    mainMenuScreen.Update();
                    break;

                case "gameScreen":
                    gameScreen.Update();
                    break;

                case "escapeMenuScreen":
                    escapeMenuScreen.Update();
                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            switch (currentScreen)
            {
                case "mainMenuScreen":
                    mainMenuScreen.Draw(_spriteBatch);
                    break;

                case "gameScreen":
                    gameScreen.Draw(_spriteBatch);
                    break;

                case "escapeMenuScreen":
                    escapeMenuScreen.Draw(_spriteBatch);
                    break;
            }

            base.Draw(gameTime);
        }

        void CheckButtons(MouseState mouseState)
        {
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                switch (currentScreen)
                {
                    case "mainMenuScreen":
                        if (mainMenuScreen.playButton.IsClicked(mouseState))
                        {
                            currentScreen = "gameScreen";
                        }

                        if (mainMenuScreen.exitButton.IsClicked(mouseState))
                        {
                            Exit();
                        }
                        break;

                    case "escapeMenuScreen":
                        if (escapeMenuScreen.resumeButton.IsClicked(mouseState))
                        {
                            currentScreen = "gameScreen";
                        }

                        if (escapeMenuScreen.exitButton.IsClicked(mouseState))
                        {
                            Exit();
                        }
                        break;
                }
            }
        }
    }
}
