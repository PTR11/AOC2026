namespace AOC2026.Tests;

[TestClass]
public sealed class Day4Tests
{
    private static readonly int? ExpectedPart1 = 31;
    private static readonly int? ExpectedPart2 = 16;

    [TestMethod]
    public void Part1Sample()
    {
        SampleAssert.Matches("Day4", ExpectedPart1, input => Day4.Program.Solve(input).Part1);
    }

    [TestMethod]
    public void Part2Sample()
    {
        SampleAssert.Matches("Day4", ExpectedPart2, input => Day4.Program.Solve(input).Part2);
    }
}
