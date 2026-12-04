namespace AOC2026.Tests;

[TestClass]
public sealed class Day3Tests
{
    private static readonly int? ExpectedPart1 = 91;
    private static readonly int? ExpectedPart2 = 196;

    [TestMethod]
    public void Part1Sample()
    {
        SampleAssert.Matches("Day3", ExpectedPart1, input => Day3.Program.Solve(input).Part1);
    }

    [TestMethod]
    public void Part2Sample()
    {
        SampleAssert.Matches("Day3", ExpectedPart2, input => Day3.Program.Solve(input).Part2);
    }
}
