using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Snake
{
    public class Snake : Game
    {
        public const int WIDTH = 800;
        public const int HEIGHT = 500;
        private const int PELLET_SIZE = 10;
        private const float MAX_MOVE_SPEED = 30f;

        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D _pellet, _rect;
        SpriteFont _font;

        List<Vector2> _snakePelletsPos;
        Vector2 _foodPos;
        float _moveSpeed; // Movements per second.
        float _tick;      // Accumulated movement time in seconds.
        int _score;
        long _timer;      // Playing time in TimeSpan ticks.
        private readonly Random _random = new Random();

        enum GameState
        {
            GamePlaying, GamePaused, GameEnded
        }

        GameState _currentGameState;
        KeyboardState _currentKey, _previousKey;
        Vector2 _currentDirection;
        Vector2 _nextDirection;
        private readonly Queue<Vector2> _directionQueue = new();
        bool _boardFilled;

        public Snake()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            Window.Title = "Snake - Lab 3";
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = WIDTH;
            _graphics.PreferredBackBufferHeight = HEIGHT + 100;
            _graphics.ApplyChanges();

            _snakePelletsPos = new List<Vector2>();
            Reset();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _pellet = Content.Load<Texture2D>("Pellet");
            _font = Content.Load<SpriteFont>("GameFont");

            _rect = new Texture2D(GraphicsDevice, 1, 1);
            _rect.SetData(new[] { Color.White });
        }

        protected override void UnloadContent()
        {
            _rect?.Dispose();
            _spriteBatch?.Dispose();
            base.UnloadContent();
        }

        protected override void Update(GameTime gameTime)
        {
            _currentKey = Keyboard.GetState();

            // A pause or resume must not also advance gameplay in this update.
            if (!HandlePause())
            {
                switch (_currentGameState)
                {
                    case GameState.GamePlaying:
                        HandleDirectionInput();
                        UpdateTimer(gameTime);
                        UpdateMovement(gameTime);
                        break;

                    case GameState.GamePaused:
                        break;

                    case GameState.GameEnded:
                        if (IsPressed(Keys.Space))
                            Reset();
                        break;
                }
            }

            _previousKey = _currentKey;
            base.Update(gameTime);
        }

        private bool IsPressed(Keys key)
        {
            return _currentKey.IsKeyDown(key) && _previousKey.IsKeyUp(key);
        }

        private void HandleDirectionInput()
        {
            // TODO 1: Detect new arrow-key / WASD presses using IsPressed().
            // Call QueueDirection() for the requested direction.
            // If two perpendicular keys arrive in the same update, process
            // the axis perpendicular to _nextDirection first.
        }

        private void QueueDirection(Vector2 direction)
        {
            // Compare against the last planned direction, not just the
            // current movement direction. Never queue a direct reversal.
            if (_directionQueue.Count >= 2 ||
                Vector2.Dot(direction, _nextDirection) != 0)
                return;

            _directionQueue.Enqueue(direction);
            _nextDirection = direction;
        }

        private void UpdateMovement(GameTime gameTime)
        {
            // TODO 2: Accumulate ElapsedGameTime.TotalSeconds in _tick.
            // While a movement interval has elapsed and the game is playing,
            // subtract the interval, dequeue one pending direction if available,
            // assign it to _currentDirection, and call MoveSnake().
        }

        private void MoveSnake()
        {
            AddNewHead();

            // When eating, retain the tail so the snake grows by one pellet.
            if (!EatFood())
                RemoveTail();

            // When not growing, the old tail is no longer occupied.
            if (CheckSnakeCrashed())
                _currentGameState = GameState.GameEnded;
        }

        private bool EatFood()
        {
            // TODO 4: Detect food consumption, update score and movement speed,
            // handle a full board, otherwise generate new food, and return true.
            return false;
        }

        private bool HandlePause()
        {
            // TODO 6: Toggle between GamePlaying and GamePaused on a new Escape
            // press. Return true only when a state change occurs.
            return false;
        }

        private void UpdateTimer(GameTime gameTime)
        {
            // TODO 6: Advance _timer while the game is playing.
            // Store elapsed time in TimeSpan ticks.
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.DimGray);

            _spriteBatch.Begin();

            // Draw the play area.
            _spriteBatch.Draw(_rect, new Rectangle(0, 0, WIDTH, HEIGHT), Color.Black);

            // Snake drawing.
            foreach (Vector2 sp in _snakePelletsPos)
            {
                if (sp.X >= 0 && sp.X < WIDTH && sp.Y >= 0 && sp.Y < HEIGHT)
                    _spriteBatch.Draw(_pellet, sp, Color.White);
            }

            // Food drawing.
            if (!_boardFilled)
                _spriteBatch.Draw(_pellet, _foodPos, Color.Lime);

            _spriteBatch.DrawString(_font, "SCORE : " + _score,
                new Vector2(10, HEIGHT + 40), Color.White);

            TimeSpan elapsed = TimeSpan.FromTicks(_timer);
            string time = $"{(long)elapsed.TotalMinutes}:{elapsed.Seconds:00}";
            _spriteBatch.DrawString(_font, "TIME : " + time,
                new Vector2(WIDTH * 3 / 4, HEIGHT + 40), Color.White);

            switch (_currentGameState)
            {
                case GameState.GamePlaying:
                    break;
                case GameState.GamePaused:
                    DrawCentredText("Pause", 0);
                    break;
                case GameState.GameEnded:
                    DrawCentredText(_boardFilled ? "You Win!" : "Game Over", 0);
                    DrawCentredText("Press SPACE to restart", 20);
                    break;
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }

        private void DrawCentredText(string text, int offsetY)
        {
            Vector2 fontSize = _font.MeasureString(text);
            _spriteBatch.DrawString(_font, text,
                new Vector2((WIDTH - fontSize.X) / 2,
                    (HEIGHT - fontSize.Y) / 2 + offsetY), Color.YellowGreen);
        }

        protected void Reset()
        {
            _snakePelletsPos.Clear();
            for (int i = 1; i <= 5; i++)
                _snakePelletsPos.Add(new Vector2(WIDTH / 2 - PELLET_SIZE * i, HEIGHT / 2));

            _moveSpeed = 5f;
            _tick = 0f;
            _currentGameState = GameState.GamePlaying;
            _currentDirection = new Vector2(1f, 0f);
            _nextDirection = _currentDirection;
            _directionQueue.Clear();
            _boardFilled = false;
            _foodPos = GetNewFoodPos();

            _score = 0;
            _timer = 0;
        }

        protected Vector2 GetNewFoodPos()
        {
            // Sample from the grid. A bounded retry handles crowded boards.
            for (int i = 0; i < 100; i++)
            {
                Vector2 returningPoint = new Vector2(
                    _random.Next(WIDTH / PELLET_SIZE) * PELLET_SIZE,
                    _random.Next(HEIGHT / PELLET_SIZE) * PELLET_SIZE);

                if (!CheckSnakePelletPos(returningPoint))
                    return returningPoint;
            }

            // Fall back to a finite search of free cells.
            List<Vector2> free = new List<Vector2>();
            for (int y = 0; y < HEIGHT; y += PELLET_SIZE)
            for (int x = 0; x < WIDTH; x += PELLET_SIZE)
            {
                Vector2 position = new Vector2(x, y);
                if (!CheckSnakePelletPos(position))
                    free.Add(position);
            }

            if (free.Count == 0)
                return new Vector2(-PELLET_SIZE, -PELLET_SIZE);

            return free[_random.Next(free.Count)];
        }

        protected bool CheckSnakePelletPos(Vector2 position)
        {
            foreach (Vector2 sp in _snakePelletsPos)
            {
                if (sp.Equals(position))
                    return true;
            }
            return false;
        }

        protected bool CheckSnakeCrashed()
        {
            // TODO 5: Check the board boundaries, then compare the head with
            // every remaining body pellet. Return true if a collision occurs.
            return false;
        }

        protected void AddNewHead()
        {
            // TODO 3: Insert the new head at the beginning of _snakePelletsPos.
        }

        protected void RemoveTail()
        {
            // TODO 3: Remove the last pellet in _snakePelletsPos.
        }

        protected Vector2 GetNewHead()
        {
            // TODO 3: Compute the next head position using _currentDirection
            // and PELLET_SIZE. Return it without modifying the list.
            return _snakePelletsPos[0];
        }
    }
}
