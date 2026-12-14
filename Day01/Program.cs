using AdventOfCode.Core;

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

namespace AdventOfCode.Year2026.Day01;

internal static class Program
{
    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    // TODO: read the puzzle at the URL above, then implement these two.
    public static long Part1(string input) => throw new NotImplementedException();

    public static long Part2(string input) => throw new NotImplementedException();
}
