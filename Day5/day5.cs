namespace Day5
{
    enum Programs
    {
        Display,
        Multiply,
        Divide,
        Replace,
        Octal,
        RemoveRightMost
    }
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

        internal static List<(string, Programs)> ParseInput(List<string> input)
        {
            var inputArray = input[0].Split(" ");
            List<(string, Programs)> parsedInput = new List<(string, Programs)>();
            foreach(string symbol in inputArray)
            {
                //Check what is bettween the [] in symbol
                int startIndex = symbol.IndexOf('[');
                int endIndex = symbol.IndexOf(']');
                string content = symbol.Substring(startIndex + 1, endIndex - startIndex - 1);

                if(content.Length == 1)
                {
                    parsedInput.Add((content, Programs.Display));
                }
                else if (content[0] == '*')
                {
                    parsedInput.Add((content[1].ToString(), Programs.Multiply));
                }
                else if (content[0] == '/')
                {
                    parsedInput.Add((content[1].ToString(), Programs.Divide));
                }
                else if (content == "bksp")
                {
                    parsedInput.Add((string.Empty, Programs.RemoveRightMost));
                }
                else if (content == "oct")
                {
                    parsedInput.Add((string.Empty, Programs.Octal));
                }
                else if (content[1] == '-' && content[2] == '>')
                {
                    parsedInput.Add((content[0].ToString()+content[3].ToString(), Programs.Replace));
                }
            }
            return parsedInput;
        }

        internal static (int Part1, int Part2) Solve(List<string> input)
        {
            var parsedInput = ParseInput(input);

            HashSet<long> part1Numbers = new HashSet<long> { 0 };
            for (int press = 0; press < 3; press++)
            {
                foreach (long number in part1Numbers.ToArray())
                {
                    foreach (var (symbol, program) in parsedInput)
                    {
                        part1Numbers.Add(ApplyProgram(number, symbol, program));
                    }
                }
            }

            HashSet<long> part2Numbers = new HashSet<long> { 0 };
            Queue<long> pendingNumbers = new Queue<long>();
            pendingNumbers.Enqueue(0);

            while (pendingNumbers.Count > 0)
            {
                long number = pendingNumbers.Dequeue();
                foreach (var (symbol, program) in parsedInput)
                {
                    long candidate = ApplyProgram(number, symbol, program);
                    if (candidate <= 9_999 && part2Numbers.Add(candidate))
                    {
                        pendingNumbers.Enqueue(candidate);
                    }
                }
            }

            int firstSumOfPossibleNumbers = checked((int)part1Numbers.Sum());
            int secondSumOfPossibleNumbers = checked((int)part2Numbers.Sum());

            return (firstSumOfPossibleNumbers, secondSumOfPossibleNumbers);
        }

        private static long ApplyProgram(long number, string symbol, Programs program)
        {
            return program switch
            {
                Programs.Multiply => number * long.Parse(symbol),
                Programs.Divide => number / long.Parse(symbol),
                Programs.RemoveRightMost => number / 10,
                Programs.Octal => long.Parse(Convert.ToString(number, 8)),
                Programs.Replace => long.Parse(number.ToString().Replace(symbol[0], symbol[1])),
                Programs.Display => number * 10 + long.Parse(symbol),
                _ => throw new ArgumentOutOfRangeException(nameof(program))
            };
        }

        static void Main(string[] args)
        {
            List<string> input = ReadFileInput("Day5/input.txt", s => s);
            var result = Solve(input);
            Console.WriteLine($"First fewest instructions: {result.Part1}");
            Console.WriteLine($"Second fewest instructions: {result.Part2}");
        }
    }
}