// --- Day 1: <title> ---
// https://adventofcode.com/2026/day/1
//
// TODO: read the puzzle at the URL above, then implement Part1/Part2 below.
// The example input is in input/sample.txt; fetch the real input with
// tools/AoCFetch (see README.md).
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

        PrintResult("Part 1", lines, Part1);
        PrintResult("Part 2", lines, Part2);
    }

    // TODO: implement Part 1 once you have read the puzzle.
    public static long Part1(string[] lines) => throw new NotImplementedException();

    // TODO: implement Part 2 (unlocks on the puzzle page after submitting Part 1).
    public static long Part2(string[] lines) => throw new NotImplementedException();

    private static void PrintResult(string label, string[] lines, Func<string[], long> solve)
    {
        try
        {
            Console.WriteLine($"{label}: {solve(lines)}");
        }
        catch (NotImplementedException)
        {
            Console.WriteLine($"{label}: not solved yet");
        }
    }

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
