namespace AOC2026.Tests;

[TestClass]
public sealed class Day7Tests
{
    private static readonly (int, int) ExpectedPart1 = (10185, 13797);
    private static readonly (int, int)? ExpectedPart2 = null;

    [TestMethod]
    public void Part1Sample()
    {
        SampleAssert.Matches("Day7", ExpectedPart1, input => Day7.Program.Solve(input).Part1);
    }

    [TestMethod]
    public void Part2Sample()
    {
        SampleAssert.Matches("Day7", ExpectedPart2, input => Day7.Program.Solve(input).Part2);
    }
}
