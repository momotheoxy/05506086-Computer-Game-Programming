using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Checker;

public class Checker : Game
{
    private const int Size = 8, Tile = 75, Screen = Size * Tile;
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _batch;
    private Texture2D _chip, _horse, _pixel;
    private MouseState _previous;
    private enum PlayerTurn { Red = -1, Yellow = 1 }
    private enum GameState { TurnBeginning, WaitingForSelection, ChipSelected, TurnEnded, GameEnded }
    private PlayerTurn _turn = PlayerTurn.Red;
    private GameState _state = GameState.TurnBeginning;
    private Point _selected;
    private bool _continuing;
    private readonly List<Point> _pieces = new();
    private readonly List<Point> _targets = new();

    // Point uses (column, row). The array uses [row, column].
    private readonly int[,] _board =
    {
        { 1,0,1,0,1,0,1,0 },
        { 0,1,0,1,0,1,0,1 },
        { 0,0,0,0,0,0,0,0 },
        { 0,0,0,0,0,0,0,0 },
        { 0,0,0,0,0,0,0,0 },
        { 0,0,0,0,0,0,0,0 },
        {-1,0,-1,0,-1,0,-1,0 },
        { 0,-1,0,-1,0,-1,0,-1 }
    };

    public Checker()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth = Screen;
        _graphics.PreferredBackBufferHeight = Screen;
        _graphics.ApplyChanges();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _batch = new SpriteBatch(GraphicsDevice);
        _chip = Content.Load<Texture2D>("Chip");
        _horse = Content.Load<Texture2D>("Horse");
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    protected override void UnloadContent()
    {
        _pixel?.Dispose();
        _batch?.Dispose();
        base.UnloadContent();
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape)) Exit();
        MouseState mouse = Mouse.GetState();
        bool clicked = IsActive && mouse.LeftButton == ButtonState.Pressed &&
            _previous.LeftButton == ButtonState.Released &&
            mouse.X >= 0 && mouse.X < Screen && mouse.Y >= 0 && mouse.Y < Screen;
        _previous = mouse;
        Point cell = new Point(mouse.X / Tile, mouse.Y / Tile);

        switch (_state)
        {
            case GameState.TurnBeginning:
                BeginTurn();
                break;
            case GameState.WaitingForSelection:
                if (clicked && _pieces.Contains(cell)) SelectPiece(cell);
                break;
            case GameState.ChipSelected:
                if (clicked) ChooseDestination(cell);
                break;
            case GameState.TurnEnded:
                FinishMove();
                break;
            case GameState.GameEnded:
                break;
        }
        base.Update(gameTime);
    }

    private static bool Inside(Point p) =>
        p.X >= 0 && p.X < Size && p.Y >= 0 && p.Y < Size;

    private int At(Point p) => _board[p.Y, p.X];
    private PlayerTurn Opponent() =>
        _turn == PlayerTurn.Red ? PlayerTurn.Yellow : PlayerTurn.Red;

    private List<Point> Moves(Point from, bool captures)
    {
        var result = new List<Point>();
        // TODO 2. Find legal destinations. Start with one forward diagonal step.
        // Add jumps when captures is true. Kings scan until the first blocker.
        return result;
    }

    private void BeginTurn()
    {
        _pieces.Clear();
        _targets.Clear();
        _continuing = false;
        // TODO 3. Collect selectable pieces in _pieces. Search all captures first.
        // Enter WaitingForSelection or GameEnded if no legal move exists.
        Window.Title = "Checker - Lab 2";
        _state = GameState.WaitingForSelection;
    }

    private void SelectPiece(Point cell)
    {
        // TODO 4. Store the cell in _selected, refresh _targets and enter ChipSelected.
    }

    private void ChooseDestination(Point cell)
    {
        // TODO 5. Validate the destination before changing the board. Remove any captured piece.
        // Store the landing cell, set _continuing for a capture and enter TurnEnded.
    }

    private void FinishMove()
    {
        // TODO 6. Promote first. If another capture exists, lock the same piece.
        // Otherwise change player and return to TurnBeginning.
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.White);
        _batch.Begin();
        for (int row = 0; row < Size; row++)
        for (int col = 0; col < Size; col++)
        {
            Point cell = new Point(col, row);
            Rectangle tile = new Rectangle(col * Tile, row * Tile, Tile, Tile);
            Color colour = (row + col) % 2 == 0 ? Color.Black : Color.White;
            if (_state == GameState.WaitingForSelection && _pieces.Contains(cell))
                colour = Color.DarkGreen;
            if (_state == GameState.ChipSelected)
            {
                if (cell == _selected) colour = Color.Blue;
                if (_targets.Contains(cell)) colour = Color.LimeGreen;
            }
            _batch.Draw(_pixel, tile, colour);
            // TODO 1. Draw nonzero cells. Use Chip for magnitude 1 and Horse for 2. Positive is yellow.
        }
        _batch.End();
        base.Draw(gameTime);
    }
}
