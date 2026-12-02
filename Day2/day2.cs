namespace Day2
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

        static void Main(string[] args)
        {
            List<string> input = ReadFileInput("Day2/inputTest.txt", s => s);

            string waypoints = "roygbv";
            int firstSteps = 0;
            int currentPosition = 0;

            foreach (char c in input[0])
            {
                int nextPosition = waypoints.IndexOf(c);
                int distance = (nextPosition - currentPosition + waypoints.Length) % waypoints.Length;
                firstSteps += distance == 0 ? waypoints.Length : distance;
                currentPosition = nextPosition;
            }
            Console.WriteLine("First steps: " + firstSteps);

            int[] counts = new int[waypoints.Length];
            foreach (char color in input[0])
            {
                int index = waypoints.IndexOf(color);
                counts[index]++;
            }

            int secondSteps = 0;
            currentPosition = 0;

            for (int i = 0; i < input[0].Length; i++)
            {
                for (int offset = 0; offset < waypoints.Length; offset++)
                {
                    int nextPosition = (currentPosition - offset + waypoints.Length)
                                       % waypoints.Length;
                    if (counts[nextPosition] == 0)
                        continue;

                    int distance = waypoints.Length - offset;
                    secondSteps += distance;
                    counts[nextPosition]--;
                    currentPosition = nextPosition;
                    break;
                }
            }

            Console.WriteLine("Second steps: " + secondSteps);
        }

    }
}
