namespace Day3
{
    class Program
    {
        static List<T> ReadFileInput<T>(string filePath, Func<string, T> parse)
        {
            List<T> input = new List<T>();
            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    while (sr.ReadLine() is string line)
                    {
                        input.Add(parse(line));
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("The file could not be read:");
                Console.WriteLine(e.Message);
            }

            return input;
        }

        static HashSet<(int x, int y)> GetPoints(List<string> input)
        {
            var points = new HashSet<(int x, int y)>();
            for (int y = 0; y < input.Count; y++)
            {
                for (int x = 0; x < input[y].Length; x++)
                {
                    if (input[y][x] == '#')
                        points.Add((x, y));
                }
            }
            return points;
        }

        static int CountSquares(HashSet<(int x, int y)> points)
        {
            int matches = 0;

            foreach (var a in points)
            {
                foreach (var b in points)
                {
                    if (b.x <= a.x || b.y != a.y) continue;

                    int distance = b.x - a.x;
                    var c = (a.x, y: a.y + distance);
                    var d = (b.x, y: b.y + distance);

                    if (points.Contains(c) && points.Contains(d))
                        matches++;
                }
            }
            return matches;
        }

        static int CountRotatedSquares(HashSet<(int x, int y)> points)
        {
            int matches = 0;

            foreach (var a in points)
            {
                foreach (var b in points)
                {
                    if (a == b) continue;

                    int dx = b.x - a.x;
                    int dy = b.y - a.y;

                    // Rotate the side vector 90 degrees: (dx, dy) -> (-dy, dx).
                    var c = (x: a.x - dy, y: a.y + dx);
                    var d = (x: b.x - dy, y: b.y + dx);

                    if (points.Contains(c) && points.Contains(d))
                        matches++;
                }
            }

            return matches / 4; // Each square is found once per side.
        }

        internal static (int Part1, int Part2) Solve(List<string> input)
        {
            var points = GetPoints(input);
            int firstSquareCounts = CountSquares(points);
            int rotatedSquareCounts = CountRotatedSquares(points);
            return (firstSquareCounts, rotatedSquareCounts);
        }

        static void Main(string[] args)
        {
            List<string> input = ReadFileInput("Day3/input.txt", s => s);
            var result = Solve(input);
            Console.WriteLine("First square counts: " + result.Part1);
            Console.WriteLine("Rotated square counts: " + result.Part2);
        }
    }
}