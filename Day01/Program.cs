// --- Day 1: Dusty Shed ---
// https://adventofcode.com/2026/day/1
//
// The Elves lost their inventory records. From the list of container ID
// numbers, find the three IDs that appear most often and multiply them.
//
// Usage:
//   dotnet run --project Day01              solve with the real puzzle input
//   dotnet run --project Day01 -- --sample  solve with the example input

namespace AdventOfCode.Year2026.Day01;

internal static class Program
{
    private static void Main(string[] args)
    {
        bool useSample = args.Contains("--sample");
        string[] lines = ReadInput(useSample);

        Console.WriteLine($"Part 1: {Part1(lines)}");

        try
        {
            Console.WriteLine($"Part 2: {Part2(lines)}");
        }
        catch (NotImplementedException)
        {
            Console.WriteLine("Part 2: not solved yet");
        }
    }

    /// <summary>
    /// Multiplies together the three IDs that appear most often in the list.
    /// </summary>
    public static long Part1(string[] lines)
    {
        var counts = new Dictionary<long, int>();
        foreach (string line in lines)
        {
            if (long.TryParse(line, out long id))
            {
                counts[id] = counts.GetValueOrDefault(id) + 1;
            }
        }

        // Note: if the real input has a tie for the last spot, adjust the
        // ordering here (AoC usually keeps the top three unambiguous).
        long product = 1;
        foreach (long id in counts.Keys.OrderByDescending(id => counts[id]).Take(3))
        {
            product *= id;
        }

        return product;
    }

    // TODO: Part 2 unlocks on the puzzle page once Part 1 is submitted.
    public static long Part2(string[] lines) => throw new NotImplementedException();

    private static string[] ReadInput(bool useSample)
    {
        string fileName = useSample ? "sample.txt" : "puzzle.txt";

        string? path = null;
        if (File.Exists(Path.Combine("input", fileName)))
        {
            path = Path.Combine("input", fileName);
        }
        else
        {
            // Fall back to walking up from the executable's location, so the
            // built binary works no matter where it is started from.
            DirectoryInfo? dir = new(AppContext.BaseDirectory);
            while (dir is not null)
            {
                string candidate = Path.Combine(dir.FullName, "input", fileName);
                if (File.Exists(candidate))
                {
                    path = candidate;
                    break;
                }

                dir = dir.Parent;
            }
        }

        if (path is null)
        {
            Console.Error.WriteLine($"Could not find input/{fileName}.");
            Console.Error.WriteLine(useSample
                ? "Expected it in the Day01/input folder."
                : "Fetch it first: dotnet run --project tools/AoCFetch -- 1");
            Environment.Exit(1);
        }

        return File.ReadAllLines(path);
    }
}
