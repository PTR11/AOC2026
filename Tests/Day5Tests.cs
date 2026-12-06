namespace AOC2026.Tests;

[TestClass]
public sealed class Day5Tests
{
    [TestMethod]
    public void Part1CountsNumbersReachableInThreePresses()
    {
        var result = Day5.Program.Solve(["[9] [9] [9] [9] [9]"]);

        Assert.AreEqual(9 + 99 + 999, result.Part1);
    }

    [TestMethod]
    public void Part2IgnoresPressesThatWouldExceedFourDigits()
    {
        var result = Day5.Program.Solve(["[9] [9] [9] [9] [9]"]);

        Assert.AreEqual(9 + 99 + 999 + 9999, result.Part2);
    }

    [TestMethod]
    public void Part2Sample()
    {
        var result = Day5.Program.Solve(["[9] [*9] [/2] [1->9] [oct] [bksp]"]);

        Assert.AreEqual(35332647, result.Part2);
    }
}
