using AdventOfCode.Core;
using System.Linq;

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
        {
            // Iterate possible candidates
            bool sequenceFound = true;

            SortedDictionary<char, int> charIndexDict = [];

            for (int i = 0; i < line.Length; ++i)
                if (line[i] != '?')
                    charIndexDict.TryAdd(line[i], i);

            List<(char character, int idx)> sortedCharIndex = [.. charIndexDict.OrderBy(kv => kv.Value).Select(kv => (kv.Key, kv.Value))];

            // Minimum number is always at least the amount of unique characters
            int minLength = sortedCharIndex.Count;

            for (int i = 0; i < sortedCharIndex.Count; ++i)
            {
                (char currentChar, int currentIdx) = sortedCharIndex[i];

                for (int j = i + 1; j < sortedCharIndex.Count; ++j)
                {
                    (char otherChar, int otherIdx) = sortedCharIndex[j];

                    int deltaIdx = otherIdx - currentIdx;

                    // Find first number that is not divisble by the distance
                    int k = 2;
                    while (deltaIdx % k++ == 0)
                        minLength = Math.Max(k, minLength);
                }
            }

            sum += minLength;
        }

        return sum;
    }

    public static long Part2(string input) => throw new NotImplementedException();
}
