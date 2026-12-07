namespace Day6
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

        static Dictionary<int, List<int>> ParseInput(List<string> input)
        {
            Dictionary<int, List<int>> graph = new();
            foreach (string line in input)
            {
                string[] parts = line.Split('-');

                int startVertex = int.Parse(parts[0].Trim());
                string[] neighbors = parts[1].Split(',');

                if (!graph.ContainsKey(startVertex))
                {
                    graph[startVertex] = new List<int>();
                }
                foreach (string neighbor in neighbors)
                {
                    if (int.TryParse(neighbor.Trim(), out int endVertex))
                    {
                        if (!graph.ContainsKey(endVertex))
                            graph[endVertex] = new List<int>();

                        graph[startVertex].Add(endVertex);
                        graph[endVertex].Add(startVertex);
                    }
                }

            }
            return graph;
        }

        internal static Dictionary<int, int> BFS(Dictionary<int, List<int>> graph, int start)
        {
            Dictionary<int, int> distances = new();
            Queue<int> queue = new();

            distances[start] = 0;
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();

                foreach (int neighbor in graph[current])
                {
                    if (!distances.ContainsKey(neighbor))
                    {
                        distances[neighbor] = distances[current] + 1;
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return distances;
        }

        internal static int FindGraphCenter(Dictionary<int, List<int>> graph)
        {
            int minEccentricity = int.MaxValue;
            int center = int.MinValue;
            foreach (int vertex in graph.Keys)
            {
                var distances = BFS(graph, vertex);
                int eccentricity = distances.Values.Max();
                if (eccentricity < minEccentricity)
                {
                    minEccentricity = eccentricity;
                    center = vertex;
                }
            }
            return center;
        }

        static (int X, int Y) FindCoordinates(Dictionary<int, List<int>> graph, int target,
            (int X, int Y) known1, (int X, int Y) known2, (int X, int Y) known3)
        {
            var corners = graph.Where(e => e.Value.Distinct().Count() == 2)
                               .Select(e => e.Key)
                               .OrderBy(id => id)
                               .ToArray();

            if (corners.Length != 4)
                throw new InvalidOperationException("Expected four corners.");

            var fromCorner = BFS(graph, corners[0]);
            int adjacent = corners.Skip(1).OrderBy(id => fromCorner[id]).First();
            int length = fromCorner[adjacent];
            var fromAdjacent = BFS(graph, adjacent);

            (int X, int Y) Local(int id)
            {
                int x = (fromCorner[id] - fromAdjacent[id] + length) / 2;
                return (x, fromCorner[id] - x);
            }

            (int X, int Y)[] Orientations((int X, int Y) p) => new[]
            {
                (p.X, p.Y), (p.X, -p.Y), (-p.X, p.Y), (-p.X, -p.Y),
                (p.Y, p.X), (p.Y, -p.X), (-p.Y, p.X), (-p.Y, -p.X)
            };

            var first = Orientations(Local(1));
            var second = Orientations(Local(2));
            var third = Orientations(Local(3));
            var result = Orientations(Local(target));

            for (int i = 0; i < first.Length; i++)
            {
                int dx = known1.X - first[i].X;
                int dy = known1.Y - first[i].Y;

                if ((second[i].X + dx, second[i].Y + dy) == known2 &&
                    (third[i].X + dx, third[i].Y + dy) == known3)
                    return (result[i].X + dx, result[i].Y + dy);
            }

            throw new InvalidOperationException("No orientation matches the references.");
        }

        internal static (int Part1, (int,int) Part2) Solve(List<string> input, int target, (int X, int Y) known1, (int X, int Y) known2, (int X, int Y) known3)
        {
            var parsedInput = ParseInput(input);

            int center = FindGraphCenter(parsedInput);

            var (x, y) = FindCoordinates(parsedInput, target, known1, known2, known3);
            return (center, (x, y));
        }

        static void Main(string[] args)
        {
            List<string> input = ReadFileInput("Day6/input.txt", s => s);

            var result = Solve(input, 2026, (47, 30), (29, 59), (56, 35));

            Console.WriteLine($"First fewest instructions: {result.Part1}");
            Console.WriteLine($"Second fewest instructions: {result.Part2.Item1}, {result.Part2.Item2}");
        }
    }
}