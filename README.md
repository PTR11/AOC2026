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
CSharpier is the default C# formatter in the devcontainer; its local .NET
tool is restored automatically when the container is created.
No local .NET installation is needed.

Create and run a console project for a day from the container terminal:

```sh
dotnet new console --name Day01 --output src/Day01 --framework net10.0
dotnet run --project src/Day01
```

## Sample tests

The [test project](Tests/AOC2026.Tests.csproj) checks both parts of each day
against that day's `inputTest.txt`. Enter the expected answers in
`ExpectedPart1` and `ExpectedPart2` in the corresponding test class:

- [Day 1](Tests/Day1Tests.cs)
- [Day 2](Tests/Day2Tests.cs)
- [Day 3](Tests/Day3Tests.cs)
- [Day 4](Tests/Day4Tests.cs)

Replace `null` with the expected number. An answer left as `null` is reported
as skipped with a reminder to configure it, not as passed. All expected
answers are initially unset so you can supply values for your sample files.

Run all sample tests from the repository root:

```sh
dotnet test Tests/AOC2026.Tests.csproj
```

Run one day independently:

```sh
dotnet test Tests/AOC2026.Tests.csproj --filter "FullyQualifiedName~Day4Tests"
```

Run one part:

```sh
dotnet test Tests/AOC2026.Tests.csproj --filter "FullyQualifiedName~Day4Tests.Part1Sample"
```

The tests call each day's `Solve` method, which is also used by its console
entry point. The day files are compiled for testing by
[Solutions/AOC2026.csproj](Solutions/AOC2026.csproj), so each day can still be
run directly, for example `dotnet run Day4/day4.cs`. Once an expected answer is configured, missing or unreadable
sample files fail the test. The files are copied to the test output directory,
so tests do not depend on the working directory.

To add a day, add its solver and a test class following the existing examples,
then add its `inputTest.txt` copy entry to the test project.
