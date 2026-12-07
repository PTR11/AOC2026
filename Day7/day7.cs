namespace Day7
{
   
    public readonly record struct Point(int X, int Y);

    public abstract record LocationInstruction(string Subject);

    public sealed record At(string Subject, Point Position)
        : LocationInstruction(Subject);

    public sealed record RelativeTo(string Subject, Point Offset, string Reference)
        : LocationInstruction(Subject);

    public sealed record Between(string Subject, string First, string Second)
        : LocationInstruction(Subject);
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

        internal static List<LocationInstruction> ParseInput(IEnumerable<string> input)
        {
            List<LocationInstruction> parsedInput = new();
            int lineNumber = 0;

            foreach (string line in input)
            {
                lineNumber++;
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                int separatorIndex = line.IndexOf(" is ", StringComparison.Ordinal);
                if (separatorIndex <= 0)
                {
                    throw new FormatException($"Invalid instruction on line {lineNumber}: '{line}'.");
                }

                string subject = line[..separatorIndex].Trim();
                string statement = line[(separatorIndex + 4)..].Trim();
                if (subject.Length == 0)
                {
                    throw new FormatException($"Missing subject on line {lineNumber}: '{line}'.");
                }

                if (statement.StartsWith("at ", StringComparison.Ordinal))
                {
                    parsedInput.Add(new At(subject, ParsePoint(statement[3..], lineNumber)));
                    continue;
                }

                if (statement.StartsWith("between ", StringComparison.Ordinal))
                {
                    string[] subjects = statement[8..].Split(" and ", StringSplitOptions.None);
                    if (subjects.Length != 2 || string.IsNullOrWhiteSpace(subjects[0]) ||
                        string.IsNullOrWhiteSpace(subjects[1]))
                    {
                        throw new FormatException($"Invalid 'between' instruction on line {lineNumber}: '{line}'.");
                    }

                    parsedInput.Add(new Between(subject, subjects[0].Trim(), subjects[1].Trim()));
                    continue;
                }

                int fromIndex = statement.IndexOf(" from ", StringComparison.Ordinal);
                if (fromIndex > 0)
                {
                    string reference = statement[(fromIndex + 6)..].Trim();
                    if (string.IsNullOrWhiteSpace(reference))
                    {
                        throw new FormatException($"Missing reference in instruction on line {lineNumber}: '{line}'.");
                    }

                    Point offset = ParsePoint(statement[..fromIndex], lineNumber);
                    parsedInput.Add(new RelativeTo(subject, offset, reference));
                    continue;
                }

                throw new FormatException($"Unrecognized instruction on line {lineNumber}: '{line}'.");
            }

            return parsedInput;
        }

        private static Point ParsePoint(string value, int lineNumber)
        {
            string[] coordinates = value.Split(',', StringSplitOptions.TrimEntries);
            if (coordinates.Length != 2 ||
                !int.TryParse(coordinates[0], System.Globalization.NumberStyles.AllowLeadingSign,
                    System.Globalization.CultureInfo.InvariantCulture, out int x) ||
                !int.TryParse(coordinates[1], System.Globalization.NumberStyles.AllowLeadingSign,
                    System.Globalization.CultureInfo.InvariantCulture, out int y))
            {
                throw new FormatException($"Invalid coordinates on line {lineNumber}: '{value}'. Expected 'x,y'.");
            }

            return new Point(x, y);
        }

        // A subject may have several definitions; some reference unknown locations or form cycles,
        // so try each one until a definition resolves.
        internal static (int, int)? PositionSolver(
            Dictionary<string, List<LocationInstruction>> parsedInput,
            string subject,
            Dictionary<string, (int, int)> resolved,
            HashSet<string> visiting)
        {
            if (resolved.TryGetValue(subject, out var known))
            {
                return known;
            }

            if (!parsedInput.TryGetValue(subject, out var definitions) || !visiting.Add(subject))
            {
                return null;
            }

            (int, int)? result = null;
            foreach (var element in definitions)
            {
                result = element switch
                {
                    At atInstruction => (atInstruction.Position.X, atInstruction.Position.Y),
                    RelativeTo relativeToInstruction =>
                        PositionSolver(parsedInput, relativeToInstruction.Reference, resolved, visiting) is var (x, y)
                            ? (x + relativeToInstruction.Offset.X, y + relativeToInstruction.Offset.Y)
                            : null,
                    Between betweenInstruction =>
                        PositionSolver(parsedInput, betweenInstruction.First, resolved, visiting) is var (x1, y1) &&
                        PositionSolver(parsedInput, betweenInstruction.Second, resolved, visiting) is var (x2, y2)
                            ? ((x1 + x2) / 2, (y1 + y2) / 2)
                            : null,
                    _ => null
                };

                if (result is not null)
                {
                    break;
                }
            }

            visiting.Remove(subject);
            if (result is (int, int) position)
            {
                resolved[subject] = position;
            }

            return result;
        }

        internal static ((int,int) Part1, (int,int)? Part2) Solve(List<string> input)
        {
            var parsedInput = ParseInput(input)
                .GroupBy(i => i.Subject)
                .ToDictionary(g => g.Key, g => g.ToList());
           

            var firstShowelCoordinates = PositionSolver(parsedInput, "SHOVEL", new(), new())
                ?? throw new InvalidOperationException("Could not resolve the SHOVEL location.");

            var secondShowelCoordinates = PositionSolver(parsedInput, "X", new(), new())
                ?? /*throw new InvalidOperationException("Could not resolve the X location.");*/ null;

            return (firstShowelCoordinates, secondShowelCoordinates);
        }

        static void Main(string[] args)
        {
            List<string> input = ReadFileInput("Day7/input.txt", s => s);

            var result = Solve(input);
            
            Console.WriteLine($"First fewest instructions: {result.Part1.Item1},{result.Part1.Item2}");
            Console.WriteLine($"Second fewest instructions: {result.Part2?.Item1},{result.Part2?.Item2}");
        }
    }
}