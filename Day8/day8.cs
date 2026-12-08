using System.Text;

namespace Day8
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

        static string GeneratePassword(string seed, long start, int length)
        {
            StringBuilder password = new StringBuilder(Math.Max(seed.Length, (int)start + length));

            password.Append(seed);

            int N = 1;
            while (password.Length < start + length)
            {
                int first = N - 1;
                int last = first + N - 1;
                for (int i = last; i >= first; i--)
                {
                    password.Append(password[i]);
                }
                N++;
            }

            return password.ToString();
        }

        static string GetReversedStepBlock(string extended, int step)
        {
            string copiedLetters = extended.Substring(step - 1, step);

            return new string(copiedLetters.Reverse().ToArray());
        }

        internal static (string? Part1, string? Part2) Solve(List<string> input)
        {
            string seed = input[0].Split(" ")[1].Trim();
            long start = long.Parse(input[1].Split(" ")[2].Trim());
            int length = int.Parse(input[2].Split(" ")[2].Trim());

            string firstPassword = GeneratePassword(seed, start, length)
                .Substring((int)start - 1, length);

            start += 100_000_000_000_000L;

            long extraCounter = 0;
            long steps = 0;
            while (seed.Length + extraCounter < start)
            {
                extraCounter = steps * (steps + 1) / 2;
                steps++;
            }

            extraCounter = (steps - 2) * (steps - 1) / 2;
            long requriedLength = start - extraCounter - seed.Length;

            string extended = GeneratePassword(seed, steps, checked((int)steps));
            string previousStepBlock = GetReversedStepBlock(extended, checked((int)(steps - 1)));
            string currentStepBlock = GetReversedStepBlock(extended, checked((int)steps));

            string secondPassword = (previousStepBlock + currentStepBlock).Substring(
                (int)requriedLength - 1,
                length
            );
            return (firstPassword, secondPassword);
        }

        static void Main(string[] args)
        {
            List<string> input = ReadFileInput("Day8/input.txt", s => s);

            var result = Solve(input);

            Console.WriteLine($"First password: {result.Part1}");
            Console.WriteLine($"Second password: {result.Part2}");
        }
    }
}
