# AOC2026

Advent of Code 2026 solutions in C#.

## Development container

Prerequisites: Docker (Docker Desktop on Windows/macOS, or Docker Engine on
Linux), VS Code, and the
[Dev Containers extension](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers).

1. Open this repository in VS Code.
2. Run **Dev Containers: Reopen in Container** from the Command Palette.
3. Wait for the container and C# Dev Kit extension to finish setting up.

The container includes the .NET 10 LTS SDK, the .NET runtime, Git, and the
`dotnet` CLI for restoring NuGet packages, building, running, and testing.
C# Dev Kit provides C# language support and debugging in VS Code.
No local .NET installation is needed.

Create and run a console project for a day from the container terminal:

```sh
dotnet new console --name Day01 --output src/Day01 --framework net10.0
dotnet run --project src/Day01
```

For test projects you add later, run `dotnet test <path-to-test.csproj>`
from the container terminal.
