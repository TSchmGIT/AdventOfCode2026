using AdventOfCode.Core;

// --- Day 4: <title> ---
// https://adventofcode.com/2026/day/4
//
// Everything around the puzzles is handled for you:
//   - Runner reads input/puzzle.txt (or input/sample.txt with --sample)
//     and prints "Part 1: ..." / "Part 2: ...".
//   - `input` passed to your parts is the file contents with trailing
//     newlines trimmed; split/parse it however the puzzle needs.
//
// Usage:
//   dotnet run --project Day04              real input
//   dotnet run --project Day04 -- --sample  example input
//   dotnet run --project Day04 -- --bench   time the implementations
//
// To pit named alternative implementations against each other, wire
// Runner.Compare into Main - see AGENTS.md ("Comparing solutions").

namespace AdventOfCode.Year2026.Day04;

internal static class Program
{
    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    // TODO: read the puzzle at the URL above, then implement these two.
    public static long Part1(string input)
    {
        input = input.Replace("\r", "");
        string[] lines = input.Split('\n');
        int sum = 0;

        foreach (string line in lines)
            sum += SolveForMinLength(line);

        return sum;
    }

    public static long Part2(string input)
    {
        input = input.Replace("\r", "");
        string line = input.Replace("\n", "");

        return SolveForMinLength(line);
    }

    private static int SolveForMinLength(string line)
    {
        int sum = 0;

        // Iterate possible candidates
        List<(int, char)> charIndexList = [];

        for (int i = 0; i < line.Length; ++i)
        {
            char c = line[i];
            if (c == '?')
                continue;

            charIndexList.Add((i, c));
        }

        // Minimum number is always at least the amount of unique characters
        int minLength = Math.Max(1, charIndexList.DistinctBy(x => x.Item2).Count());

        HashSet<int> distances = [];

        for (int i = 0; i < charIndexList.Count; ++i)
        {
            (int currentIdx, char currentChar) = charIndexList[i];

            for (int j = i + 1; j < charIndexList.Count; ++j)
            {
                (int otherIdx, char otherChar) = charIndexList[j];

                int deltaIdx = otherIdx - currentIdx;
                if (currentChar != otherChar)
                    distances.Add(deltaIdx);
            }
        }

        while (distances.Any(d => d % minLength == 0) && minLength < line.Length)
            minLength++;

        sum += minLength;
#if DEBUG
        //Console.WriteLine($"{line} -> {minLength}");
#endif

        return sum;
    }
}
