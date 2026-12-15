using AdventOfCode.Core;
using System.Collections;
using System.Runtime.CompilerServices;

// --- Day 1: <title> ---
// https://adventofcode.com/2026/day/1
//
// Everything around the puzzles is handled for you:
//   - Runner reads input/puzzle.txt (or input/sample.txt with --sample)
//     and prints "Part 1: ..." / "Part 2: ...".
//   - `input` passed to your parts is the file contents with trailing
//     newlines trimmed; split/parse it however the puzzle needs.
//
// Usage:
//   dotnet run --project Day01              real input
//   dotnet run --project Day01 -- --sample  example input
//   dotnet run --project Day01 -- --bench   time the implementations
//
// To pit named alternative implementations against each other, wire
// Runner.Compare into Main - see AGENTS.md ("Comparing solutions").

namespace AdventOfCode.Year2026.Day01;

internal static class Program
{
    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    public static long Part1(string input)
    {
        var inputNumbers = input.Split('\n').Select(long.Parse);

        Dictionary<long, int> idDict = [];

        foreach (long id in inputNumbers)
        {
            if (!idDict.TryAdd(id, 1))
                idDict[id]++;
        }

        PriorityQueue<long, int> idQueue = new(idDict.Select(kv => (kv.Key, kv.Value)), Comparer<int>.Create((a, b) => b.CompareTo(a)));

        int n = 3;
        long result = 1;
        for (int i = 0; i < n; ++i)
            result *= idQueue.Dequeue();

        return result;
    }

    public static long Part2(string input)
    {
        var inputNumbers = input.Split('\n').Select(long.Parse);

        Dictionary<long, int> idDict = [];

        foreach (long id in inputNumbers)
        {
            if (!idDict.TryAdd(id, 1))
                idDict[id]++;
        }

        PriorityQueue<long, int> idQueue = new(idDict.Select(kv => (kv.Key, kv.Value)));

        int n = 3;
        long result = 1;
        for (int i = 0; i < n; ++i)
            result *= idQueue.Dequeue();

        return result;
    }
}
