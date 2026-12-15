using AdventOfCode.Core;
using System.Collections;
using System.Runtime.CompilerServices;

// --- Day 2: <title> ---
// https://adventofcode.com/2026/day/2
//
// Everything around the puzzles is handled for you:
//   - Runner reads input/puzzle.txt (or input/sample.txt with --sample)
//     and prints "Part 1: ..." / "Part 2: ...".
//   - `input` passed to your parts is the file contents with trailing
//     newlines trimmed; split/parse it however the puzzle needs.
//
// Usage:
//   dotnet run --project Day02              real input
//   dotnet run --project Day02 -- --sample  example input
//   dotnet run --project Day02 -- --bench   time the implementations
//
// To pit named alternative implementations against each other, wire
// Runner.Compare into Main - see AGENTS.md ("Comparing solutions").

namespace AdventOfCode.Year2026.Day02;

internal static class Program
{
    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    public static readonly char[] SERIES = ['r', 'o', 'y', 'g', 'b', 'v'];
    public static readonly int[] DIST = [6, 1, 2, 3, 4, 5];

    public static long Part1(string input)
    {
        return CalculateSteps(input);
    }

    public static long Part2(string input)
    {
        Dictionary<char, int> distDict = [];
        for (int i = 0; i < SERIES.Length; ++i)
            distDict.Add(SERIES[i], DIST[i]);

        char[] instructions = input.ToCharArray();
        instructions.Sort((a, b) => distDict[b].CompareTo(distDict[a]));

        string newInput = new string(instructions);
        return CalculateSteps(newInput);
    }

    private static long CalculateSteps(string input)
    {
        int currentIndex = 0;
        int steps = 0;
        foreach (char next in input)
        {
            do
            {
                steps++;
                currentIndex = (currentIndex + 1) % SERIES.Length;
            } while (SERIES[currentIndex] != next);
        }

        return steps;
    }
}
