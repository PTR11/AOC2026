namespace AOC2026.Tests;

[TestClass]
public sealed class Day6Tests
{
    private static readonly int ExpectedPart1 = 6;
    private static readonly (int, int)? ExpectedPart2 = (12, 22);

    [TestMethod]
    public void Part1Sample()
    {
        SampleAssert.Matches("Day6", ExpectedPart1, input => Day6.Program.Solve(input, 7, (11,20), (10, 22), (12, 20)).Part1);
    }

    [TestMethod]
    public void Part2Sample()
    {
        SampleAssert.Matches("Day6", ExpectedPart2, input => Day6.Program.Solve(input, 7, (11,20), (10, 22), (12, 20)).Part2);
    }
}
