using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame_1._1___Titles__Textures_and_Colors
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Rectangle window;

        Texture2D dinotexture;
        Texture2D moontexture;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 500;
            _graphics.ApplyChanges();

            this.Window.Title = "My First Monogame Game";


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            dinotexture = Content.Load<Texture2D>("dino"); // Stores image in variable
            moontexture = Content.Load <Texture2D>("moon");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Bisque);

            _spriteBatch.Begin();
            _spriteBatch.Draw(dinotexture, new Vector2(10,10), Color.DarkOliveGreen);
            _spriteBatch.Draw(dinotexture, new Vector2(270, 10), Color.Thistle);
            _spriteBatch.End();

            _spriteBatch.Begin();
            _spriteBatch.Draw(moontexture, new Vector2(550, 70), Color.DarkRed);
            _spriteBatch.Draw(moontexture, new Vector2(550, 280), Color.LightYellow);
            _spriteBatch.End();


            base.Draw(gameTime);
        }
    }
}
