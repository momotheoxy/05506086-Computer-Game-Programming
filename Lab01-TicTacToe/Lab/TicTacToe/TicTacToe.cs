using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace TicTacToe
{
    public class TicTacToe : Game
    {
        private const int BoardSize = 3;
        private const int CellSize = 200;
        private const int ScreenSize = BoardSize * CellSize;

        private readonly GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _line, _circle, _cross;
        private MouseState _previousMouseState;

        private int[,] _gameTable;

        public TicTacToe()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.AllowUserResizing = false;
            Window.Title = "Tic-Tac-Toe";
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = ScreenSize;
            _graphics.PreferredBackBufferHeight = ScreenSize;
            _graphics.ApplyChanges();

            _gameTable = new int[BoardSize, BoardSize];
            _previousMouseState = Mouse.GetState();

            // TODO: Add and initialise variables for turns and game results.

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Load a Texture2D from a file
            _line = Content.Load<Texture2D>("Line");
            _circle = Content.Load<Texture2D>("Circle");
            _cross = Content.Load<Texture2D>("Cross");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            MouseState mouseState = Mouse.GetState();

            // A click is the transition from released to pressed.
            if (IsActive && mouseState.LeftButton == ButtonState.Pressed &&
                _previousMouseState.LeftButton == ButtonState.Released)
            {
                // Validate pixel coordinates before converting to array indices.
                if (mouseState.X >= 0 && mouseState.X < ScreenSize &&
                    mouseState.Y >= 0 && mouseState.Y < ScreenSize)
                {
                    int column = mouseState.X / CellSize;
                    int row = mouseState.Y / CellSize;

                    // TODO: Check whether the game is still in progress and the cell is empty.
                    // TODO: Place the current player's mark and change turns after a valid move.
                }
            }

            _previousMouseState = mouseState;

            // TODO: Check all winning conditions and detect a draw.
            // TODO: Prevent further moves once the game ends.

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();

            // TODO: Draw O and X according to _gameTable[row, column].


            //Draw Lines for game board
            _spriteBatch.Draw(_line, new Vector2(0, CellSize), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            _spriteBatch.Draw(_line, new Vector2(0, CellSize * 2), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);


            _spriteBatch.Draw(_line, new Vector2(CellSize, 0), null, Color.White, MathHelper.Pi / 2, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            _spriteBatch.Draw(_line, new Vector2(CellSize * 2, 0), null, Color.White, MathHelper.Pi / 2, Vector2.Zero, 1f, SpriteEffects.None, 0f);

            // TODO: Draw a line across the winning cells (not for a draw).


            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}