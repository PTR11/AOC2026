namespace Day1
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

        internal static (int Part1, int Part2) Solve(List<int> input)
        {
            Dictionary<int, int> idsMap = new Dictionary<int, int>();
            foreach (int line in input)
            {
                if (idsMap.ContainsKey(line))
                {
                    idsMap[line]++;
                }
                else
                {
                    idsMap[line] = 1;
                }
            }
            idsMap = idsMap.OrderByDescending(kvp => kvp.Value).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            int firstResult = idsMap.ElementAt(0).Key * idsMap.ElementAt(1).Key * idsMap.ElementAt(2).Key;
            int secondResult = idsMap.ElementAt(^1).Key * idsMap.ElementAt(^2).Key * idsMap.ElementAt(^3).Key;
            return (firstResult, secondResult);
        }

        static void Main(string[] args)
        {
            List<int> input = ReadFileInput("Day1/input.txt", int.Parse);
            var result = Solve(input);
            Console.WriteLine("First result: " + result.Part1);
            Console.WriteLine("Second result: " + result.Part2);
        }

    }
}
