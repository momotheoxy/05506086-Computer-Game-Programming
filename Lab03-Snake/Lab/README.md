# 05506086 Computer Game Programming – Lab 3: Snake (Lab)

Install the .NET 10 SDK. From this folder, run:

```powershell
dotnet run --project Snake/Snake.csproj
```

The project uses MonoGame 3.8.6.1 and the same Content Builder setup as Lab 2. The first restore needs internet; the content builder creates Pellet.xnb and GameFont.xnb automatically. The original SpriteFont requires Arial to be installed on the machine.

If package downloads fail, retry:

```powershell
dotnet restore Snake/Snake.csproj --disable-parallel --no-http-cache
dotnet run --project Snake/Snake.csproj
```

Controls in the completed game: arrow keys or WASD to turn, Escape to pause/resume, Space to restart after game over.

The board is 800 x 500, with 10-pixel grid cells. The snake initially has five pellets and moves five cells per second. Each food increases the score, grows the snake by one cell and increases speed by 10%, capped at 30 movements per second. Food cannot overlap the snake. The snake cannot reverse directly. Touching a boundary or its own body ends the game.

## Start in Snake/Snake.cs

The starter displays the initial snake, food and information panel. The rendering, content loading, reset, food placement and state switch are provided.

Implement the six TODO exercises:

1. Directional input: buffer one valid turn per movement, based on the last movement direction.
2. Movement timing: accumulate elapsed seconds and advance when a movement interval is reached.
3. Body movement: implement GetNewHead, AddNewHead and RemoveTail together. Complete TODOs 1–3 before testing the moving snake.
4. Food and growth: detect food, update the score and speed, retain the tail when growing, and generate replacement food unless the board is full.
5. Collisions: detect leaving the board or touching the remaining snake body.
6. Game time and pause: implement HandlePause and UpdateTimer, ensuring time and movement stop while paused.

## Checkpoints

- On launch, the snake has five pellets, the score and timer are zero, and the food lies on the grid outside the snake.
- After TODOs 1–3, movement begins at five cells per second; direct reversal is prohibited.
- After TODO 4, eating adds one pellet and one point; the next food never overlaps the snake.
- After TODO 5, wall and self-collisions end the game. Space restarts it.
- After TODO 6, Escape toggles pause/resume once per press, and both the snake and timer remain frozen while paused.
- After restart, the snake has five pellets, the initial speed, rightward direction, and zero score, movement accumulator and timer.
