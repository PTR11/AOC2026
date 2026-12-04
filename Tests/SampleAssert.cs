namespace AOC2026.Tests;

internal static class SampleAssert
{
    internal static void Matches(string day, int? expected, Func<List<string>, int> solve)
    {
        if (expected is null)
        {
            Assert.Inconclusive($"Set the expected answer in {day}Tests.cs before running this test.");
            return;
        }

        string path = Path.Combine(AppContext.BaseDirectory, day, "inputTest.txt");
        List<string> input = File.ReadAllLines(path).ToList();
        int actual = solve(input);
        Assert.AreEqual(expected.Value, actual, $"{day} sample result does not match.");
    }
}
