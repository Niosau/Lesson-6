using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Lesson_6
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D pacTexture, pacTextureUp, pacTextureDown, pacTextureLeft, pacTextureRight;
        Rectangle pacLocation;
        Vector2 pacSpeed;
        KeyboardState keyboardState;
        MouseState mouseState;
        List<Rectangle> coins;
        Texture2D exitTexture;
        Rectangle exitRect;
        Texture2D barrierTexture;
        List<Rectangle> barriers;
        Texture2D coinTexture;
        Rectangle coinRect;
        Rectangle window;




        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            pacTextureLeft = Content.Load<Texture2D>("PacLeft");
            pacTextureRight = Content.Load<Texture2D>("PacRight");
            pacTextureUp = Content.Load<Texture2D>("PacUp");
            pacTextureDown = Content.Load<Texture2D>("PacDown");
            // Barrier
            barrierTexture = Content.Load<Texture2D>("rock_barrier");
            // Exit
            exitTexture = Content.Load<Texture2D>("hobbit_door");
            // Coin
            coinTexture = Content.Load<Texture2D>("coin");
            // TODO: use this.Content to load your game content here
            pacTexture = pacTextureRight;
            pacLocation = new Rectangle(10, 10, 75, 75);
            barriers = new List<Rectangle>();
            barriers.Add(new Rectangle(0, 250, 350, 75));
            barriers.Add(new Rectangle(0, 250, 350, 75));
            barriers.Add(new Rectangle(450, 250, 350, 75));
            coins = new List<Rectangle>();
            coins.Add(new Rectangle(400, 50, coinTexture.Width, coinTexture.Height));
            coins.Add(new Rectangle(475, 50, coinTexture.Width, coinTexture.Height));
            coins.Add(new Rectangle(200, 300, coinTexture.Width, coinTexture.Height));
            coins.Add(new Rectangle(400, 300, coinTexture.Width, coinTexture.Height));
        
            exitRect = new Rectangle(700, 380, 100, 100);
            window = new Rectangle(0, 0, 800, 480);
            _graphics.PreferredBackBufferWidth = window.Width;  // set this value to the desired width of your window
            _graphics.PreferredBackBufferHeight = window.Height;   // set this value to the desired height of your window 
            _graphics.ApplyChanges();
            base.Initialize();
        }

        protected override void LoadContent()
        {

            _spriteBatch = new SpriteBatch(GraphicsDevice);
            pacTextureLeft = Content.Load<Texture2D>("PacLeft");
            pacTextureRight = Content.Load<Texture2D>("PacRight");
            pacTextureUp = Content.Load<Texture2D>("PacUp");
            pacTextureDown = Content.Load<Texture2D>("PacDown");
            // Barrier
            barrierTexture = Content.Load<Texture2D>("rock_barrier");
            // Exit
            exitTexture = Content.Load<Texture2D>("hobbit_door");
            // Coin
            coinTexture = Content.Load<Texture2D>("coin");
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();
            if (window.Contains(pacLocation))
            {


            }
            else
            {
                pacLocation.Offset(-pacSpeed - pacSpeed);

            }
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            pacSpeed = new Vector2();
            keyboardState = Keyboard.GetState();
            pacSpeed = Vector2.Zero;
            if (keyboardState.IsKeyDown(Keys.Up) || keyboardState.IsKeyDown(Keys.W))
            {
                pacSpeed.Y -= 2;
                pacTexture = pacTextureUp;
            }
            if (keyboardState.IsKeyDown(Keys.Down) || keyboardState.IsKeyDown(Keys.S))
            {
                pacSpeed.Y += 2;
                pacTexture = pacTextureDown;
            }
            if (keyboardState.IsKeyDown(Keys.Left) || keyboardState.IsKeyDown(Keys.A))
            {
                pacSpeed.X -= 2;
                pacTexture = pacTextureLeft;
            }
            if (keyboardState.IsKeyDown(Keys.Right) || keyboardState.IsKeyDown(Keys.D))
            {
                pacSpeed.X += 2;
                pacTexture = pacTextureRight;
            }
            
            pacLocation.Offset(pacSpeed);
            pacLocation.X += (int)pacSpeed.X;
            pacLocation.Y += (int)pacSpeed.Y;
            foreach (Rectangle barrier in barriers)
                if (pacLocation.Intersects(barrier))
                    pacLocation.Offset(-pacSpeed - pacSpeed);
            
            if (pacLocation.Intersects(coinRect))
            {
                coinRect.Location = new Point(800, 480);
            }
            if (mouseState.LeftButton == ButtonState.Pressed && exitRect.Contains(pacLocation))
                if (exitRect.Contains(mouseState.X, mouseState.Y))
                    Exit();
            
            for (int i = 0; i < coins.Count; i++)
            {
                if (pacLocation.Intersects(coins[i]))
                {
                    coins.RemoveAt(i);
                    i--;
                }
            }
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            foreach (Rectangle barrier in barriers)
                _spriteBatch.Draw(barrierTexture, barrier, Color.White);
            _spriteBatch.Draw(exitTexture, exitRect, Color.White);
            _spriteBatch.Draw(pacTexture, pacLocation, Color.White);
            foreach (Rectangle coin in coins)
                _spriteBatch.Draw(coinTexture, coin, Color.White);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
