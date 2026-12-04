namespace AOC2026.Tests;

[TestClass]
public sealed class Day1Tests
{
    private static readonly int? ExpectedPart1 = 186276;
    private static readonly int? ExpectedPart2 = 193050;

    [TestMethod]
    public void Part1Sample()
    {
        SampleAssert.Matches("Day1", ExpectedPart1,
            input => Day1.Program.Solve(input.Select(int.Parse).ToList()).Part1);
    }

    [TestMethod]
    public void Part2Sample()
    {
        SampleAssert.Matches("Day1", ExpectedPart2,
            input => Day1.Program.Solve(input.Select(int.Parse).ToList()).Part2);
    }
}
