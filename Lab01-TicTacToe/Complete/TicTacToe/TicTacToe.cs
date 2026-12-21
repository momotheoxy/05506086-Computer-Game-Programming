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

        private bool _isCircleTurn;
        private bool _isGameEnded;
        private bool _isOWon;
        private bool _isGameDraw;

        private int[,] _gameTable;

        private Point _winStart, _winEnd;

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

            _isCircleTurn = true;
            _isGameEnded = false;
            _isGameDraw = false;
            _previousMouseState = Mouse.GetState();
            Window.Title = "Tic-Tac-Toe - O to play";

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
                _previousMouseState.LeftButton == ButtonState.Released &&
                !_isGameEnded)
            {
                // Validate pixel coordinates before converting to array indices.
                if (mouseState.X >= 0 && mouseState.X < ScreenSize &&
                    mouseState.Y >= 0 && mouseState.Y < ScreenSize)
                {
                    int column = mouseState.X / CellSize;
                    int row = mouseState.Y / CellSize;

                    // A move is valid only when the cell is empty.
                    if (_gameTable[row, column] == 0)
                    {
                        if (_isCircleTurn)
                            _gameTable[row, column] = 1;
                        else
                            _gameTable[row, column] = -1;

                        _isCircleTurn = !_isCircleTurn;
                        CheckGameResult();

                        if (_isGameDraw)
                            Window.Title = "Tic-Tac-Toe - Draw!";
                        else if (_isGameEnded)
                            Window.Title = _isOWon ? "Tic-Tac-Toe - O wins!" : "Tic-Tac-Toe - X wins!";
                        else
                            Window.Title = _isCircleTurn ? "Tic-Tac-Toe - O to play" : "Tic-Tac-Toe - X to play";
                    }
                }
            }

            _previousMouseState = mouseState;
            base.Update(gameTime);
        }

        // Evaluate the result only after a valid move.
        private void CheckGameResult()
        {
            // Check all eight winning lines before checking for a draw.
            if (_gameTable[0, 0] == _gameTable[1, 0] &&
                _gameTable[1, 0] == _gameTable[2, 0] &&
                _gameTable[0, 0] != 0)
            {
                _isGameEnded = true;
                _winStart = new Point(0, 0);
                _winEnd = new Point(0, 2);
                _isOWon = _gameTable[0, 0] > 0;
            }
            else if (_gameTable[0, 1] == _gameTable[1, 1] &&
                _gameTable[1, 1] == _gameTable[2, 1] &&
                _gameTable[0, 1] != 0)
            {
                _isGameEnded = true;
                _winStart = new Point(1, 0);
                _winEnd = new Point(1, 2);
                _isOWon = _gameTable[0, 1] > 0;
            }
            else if (_gameTable[0, 2] == _gameTable[1, 2] &&
               _gameTable[1, 2] == _gameTable[2, 2] &&
                _gameTable[0, 2] != 0)
            {
                _isGameEnded = true;
                _winStart = new Point(2, 0);
                _winEnd = new Point(2, 2);
                _isOWon = _gameTable[0, 2] > 0;
            }
            else if (_gameTable[0, 0] == _gameTable[0, 1] &&
               _gameTable[0, 1] == _gameTable[0, 2] &&
                _gameTable[0, 0] != 0)
            {
                _isGameEnded = true;
                _winStart = new Point(0, 0);
                _winEnd = new Point(2, 0);
                _isOWon = _gameTable[0, 0] > 0;
            }
            else if (_gameTable[1, 0] == _gameTable[1, 1] &&
               _gameTable[1, 1] == _gameTable[1, 2] &&
                _gameTable[1, 0] != 0)
            {
                _isGameEnded = true;
                _winStart = new Point(0, 1);
                _winEnd = new Point(2, 1);
                _isOWon = _gameTable[1, 0] > 0;
            }
            else if (_gameTable[2, 0] == _gameTable[2, 1] &&
              _gameTable[2, 1] == _gameTable[2, 2] &&
                _gameTable[2, 0] != 0)
            {
                _isGameEnded = true;
                _winStart = new Point(0, 2);
                _winEnd = new Point(2, 2);
                _isOWon = _gameTable[2, 0] > 0;
            }
            else if (_gameTable[0, 0] == _gameTable[1, 1] &&
             _gameTable[1, 1] == _gameTable[2, 2] &&
                _gameTable[0, 0] != 0)
            {
                _isGameEnded = true;
                _winStart = new Point(0, 0);
                _winEnd = new Point(2, 2);
                _isOWon = _gameTable[0, 0] > 0;
            }
            else if (_gameTable[2, 0] == _gameTable[1, 1] &&
            _gameTable[1, 1] == _gameTable[0, 2] &&
                _gameTable[2, 0] != 0)
            {
                _isGameEnded = true;
                _winStart = new Point(0, 2);
                _winEnd = new Point(2, 0);
                _isOWon = _gameTable[2, 0] > 0;
            }


            // A full board is a draw only when no player has won.
            if (!_isGameEnded)
            {
                bool isBoardFull = true;
                for (int row = 0; row < BoardSize; row++)
                {
                    for (int column = 0; column < BoardSize; column++)
                    {
                        if (_gameTable[row, column] == 0)
                            isBoardFull = false;
                    }
                }

                if (isBoardFull)
                {
                    _isGameDraw = true;
                    _isGameEnded = true;
                }
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();


            // Draw the marks using the board data, not mouse coordinates.
            for (int row = 0; row < BoardSize; row++)
            {
                for (int column = 0; column < BoardSize; column++)
                {
                    Vector2 position = new Vector2(column * CellSize, row * CellSize);
                    if (_gameTable[row, column] == 1)
                    {
                        _spriteBatch.Draw(_circle, position, null, Color.White,
                            0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                    }
                    else if (_gameTable[row, column] == -1)
                    {
                        _spriteBatch.Draw(_cross, position, null, Color.White,
                            0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
                    }
                }
            }

            //Lines
            _spriteBatch.Draw(_line, new Vector2(0, CellSize), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            _spriteBatch.Draw(_line, new Vector2(0, CellSize * 2), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);


            _spriteBatch.Draw(_line, new Vector2(CellSize, 0), null, Color.White, MathHelper.Pi / 2, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            _spriteBatch.Draw(_line, new Vector2(CellSize * 2, 0), null, Color.White, MathHelper.Pi / 2, Vector2.Zero, 1f, SpriteEffects.None, 0f);

            // Draw the winning line only when a player wins.
            // Keep the original red line and use its vertical centre as the origin.
            if (_isGameEnded && !_isGameDraw)
            {
                Vector2 lineOrigin = new Vector2(0, _line.Height / 2f);
                float diagonalScale = System.MathF.Sqrt(2f);

                if (_winStart.X == _winEnd.X)
                {
                    _spriteBatch.Draw(_line,
                        new Vector2(_winStart.X * CellSize + CellSize / 2f, 0),
                        null, Color.Red, MathHelper.PiOver2, lineOrigin,
                        1f, SpriteEffects.None, 0f);
                }
                else if (_winStart.Y == _winEnd.Y)
                {
                    _spriteBatch.Draw(_line,
                        new Vector2(0, _winStart.Y * CellSize + CellSize / 2f),
                        null, Color.Red, 0f, lineOrigin,
                        1f, SpriteEffects.None, 0f);
                }
                else if (_winStart.X == _winStart.Y)
                {
                    _spriteBatch.Draw(_line, Vector2.Zero, null, Color.Red,
                        MathHelper.PiOver4, lineOrigin, new Vector2(diagonalScale, 1f),
                        SpriteEffects.None, 0f);
                }
                else
                {
                    _spriteBatch.Draw(_line, new Vector2(0, ScreenSize), null, Color.Red,
                        -MathHelper.PiOver4, lineOrigin, new Vector2(diagonalScale, 1f),
                        SpriteEffects.None, 0f);
                }
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
