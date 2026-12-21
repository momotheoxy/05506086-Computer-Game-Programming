# 05506086 Computer Game Programming — 2/2569
## Level 1 — Lab 1: Tic-Tac-Toe (Complete)

Ungraded practice. No submission or G-Points.

### Setup

- .NET 10 SDK and a compatible C# IDE (e.g. VS Code with C# Dev Kit).
- MonoGame DesktopGL 3.8.6.1, pinned in both projects. Follow the OS prerequisites in the official [Getting Started guide](https://docs.monogame.net/articles/tutorials/getting_started/).
- Internet access for the first NuGet restore. No separate legacy content editor or .NET 8 runtime is required by this configuration.

### Run

From the folder containing this README and `TicTacToe.sln`:

```sh
dotnet build TicTacToe/TicTacToe.csproj
dotnet run --project TicTacToe/TicTacToe.csproj --no-build
```

In an IDE, open the solution and select **TicTacToe**, not **TicTacToe.Content**, as the startup project. The student version initially displays an empty board.

### Resources

The three original JPEGs are supplied in `TicTacToe.Content/Assets/`. The separate Content Builder project converts them to XNB during the game build. `Builder/Builder.cs` already includes all three. Do not edit the builder or import new images in Lab 1. The runtime still uses `Content.Load<Texture2D>("Line")` and the corresponding names `Circle` and `Cross`.

### Practice

This is the complete reference. Compare the implementation with your own after attempting the lab. Test valid and invalid moves, mouse hold/drag, all winning directions, draws, a win on the final move, and clicks after game over. Press Escape to exit.

AI may be used according to the course policy. Understand and verify any generated code.

For later labs: [MonoGame Content Builder](https://docs.monogame.net/articles/getting_started/content_pipeline/content_builder/index.html).
