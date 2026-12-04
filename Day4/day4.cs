namespace Day4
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

        static int MinimumInstructions(string barcode)
        {
            for (int k = 1; k <= barcode.Length; k++)
            {
                // Each slot represents one instruction in the repeating pattern.
                char[] instructions = new char[k];
                bool works = true;

                for (int i = 0; i < barcode.Length; i++)
                {
                    char color = barcode[i];
                    if (color == '?')
                        continue;

                    int slot = i % k;
                    if (instructions[slot] == '\0')
                    {
                        instructions[slot] = color;
                    }
                    else if (instructions[slot] != color)
                    {
                        works = false;
                        break;
                    }
                }

                if (works)
                    return k;
            }

            return 0;
        }

        internal static (int Part1, int Part2) Solve(List<string> input)
        {
            int firstFewestInstructions = 0;

            foreach (string line in input)
            {
                int instructions = MinimumInstructions(line);
                firstFewestInstructions += instructions;
            }

            string mergedLines = string.Join("", input);
            int secondFewestInstructions = MinimumInstructions(mergedLines);
            return (firstFewestInstructions, secondFewestInstructions);
        }

        static void Main(string[] args)
        {
            List<string> input = ReadFileInput("Day4/input.txt", s => s);
            var result = Solve(input);
            Console.WriteLine($"First fewest instructions: {result.Part1}");
            Console.WriteLine($"Second fewest instructions: {result.Part2}");
        }
    }
}