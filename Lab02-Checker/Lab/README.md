# 05506086 Computer Game Programming – Lab 2: Checkers (Lab)

Install the .NET 10 SDK. From this folder run `dotnet run --project Checker/Checker.csproj`. The first restore needs internet. If a package download fails, retry `dotnet restore --disable-parallel --no-http-cache` and run again. Content builds automatically. Escape exits.

Start in Checker/Checker.cs. The initial window shows an empty checkerboard. Implement TODO 1–6 in order. Start with ordinary pieces and moves, then add captures and kings. The switch in Update supplies the state structure. Try each checkpoint before consulting the reference.

## Course rules
Red starts at the bottom and moves up. Yellow moves down. Regular pieces move one diagonal step or jump one adjacent opponent forward. Kings slide both ways along clear diagonals and land immediately beyond a captured opponent. Any available capture takes priority over ordinary moves. Choose any legal capture, then continue with that piece until no further capture exists. Promotion on the far row takes effect immediately. A player with no legal move loses.

## Checks
Use zero-based (column, row) coordinates. For each custom position, temporarily clear the starting array and place only the listed pieces. Red starts. Restore the original array afterwards.

- Opening board: four selectable red pieces. Move (0,6) to (1,5). Yellow plays next.
- Red king (0,6), red regular (1,5), yellow regular (3,3). The king cannot capture through its teammate.
- Red (0,6) and (6,6), yellow (1,5), (3,3) and (5,5). Jump to (2,4). Click (6,6). Only the continuation to (4,2) should remain available.
- Red (0,2), yellow (1,1) and (4,2). Jump to (2,0), promote and capture backwards to (5,3). Red wins. Further clicks leave the board unchanged.
- Red (0,2), yellow (1,1) and (2,0). Red has no legal move. Yellow wins.
