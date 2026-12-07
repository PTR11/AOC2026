namespace AOC2026.Tests;

internal static class SampleAssert
{
    internal static void Matches<T>(string day, T? expected, Func<List<string>, T> solve)
    {
        if (expected is null)
        {
            Assert.Inconclusive($"Set the expected answer in {day}Tests.cs before running this test.");
            return;
        }

        string path = Path.Combine(AppContext.BaseDirectory, day, "inputTest.txt");
        List<string> input = File.ReadAllLines(path).ToList();
        T actual = solve(input);
        Assert.AreEqual(expected, actual, $"{day} sample result does not match.");
    }
}
