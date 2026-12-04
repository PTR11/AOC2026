namespace AOC2026.Tests;

[TestClass]
public sealed class Day2Tests
{
    private static readonly int? ExpectedPart1 = 16;
    private static readonly int? ExpectedPart2 = 32;

    [TestMethod]
    public void Part1Sample()
    {
        SampleAssert.Matches("Day2", ExpectedPart1, input => Day2.Program.Solve(input).Part1);
    }

    [TestMethod]
    public void Part2Sample()
    {
        SampleAssert.Matches("Day2", ExpectedPart2, input => Day2.Program.Solve(input).Part2);
    }
}
