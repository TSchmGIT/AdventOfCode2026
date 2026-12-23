using System.Net.Http.Headers;
using AdventOfCode.Core;

// --- Day 7: <title> ---
// https://adventofcode.com/2026/day/7
//
// Everything around the puzzles is handled for you:
//   - Runner reads input/puzzle.txt (or input/sample.txt with --sample)
//     and prints "Part 1: ..." / "Part 2: ...".
//   - `input` passed to your parts is the file contents with trailing
//     newlines trimmed; split/parse it however the puzzle needs.
//
// Usage:
//   dotnet run --project Day07              real input
//   dotnet run --project Day07 -- --sample  example input
//   dotnet run --project Day07 -- --bench   time the implementations
//
// To pit named alternative implementations against each other, wire
// Runner.Compare into Main - see AGENTS.md ("Comparing solutions").

namespace AdventOfCode.Year2026.Day07;

internal static class Program
{
    private enum CoordType
    {
        Absolute,
        Relative,
        Between
    }

    private class CoordDesc(CoordType coordType, string coord, params string[] parameters)
    {
        public readonly string coordName = coord;
        public Vector2Int? coord { get; private set; } = null;
        private readonly CoordType coordType = coordType;
        private readonly string[] parameters = parameters;

        public Vector2Int? FindCoordinate(Dictionary<string, List<CoordDesc>> coordDescs)
        {
            if (coord.HasValue)
                return coord.Value;

            Vector2Int Offset() => new(int.Parse(parameters[0]), int.Parse(parameters[1]));

            Vector2Int? Midpoint()
            {
                if (!coordDescs.TryGetValue(parameters[0], out var descA) ||
                    !coordDescs.TryGetValue(parameters[1], out var descB))
                    return null;

                Vector2Int? a = descA.First(d => d.FindCoordinate(coordDescs) != null).coord;
                Vector2Int? b = descB.First(d => d.FindCoordinate(coordDescs) != null).coord;

                return a + (b - a) / 2;
            }

            coord = coordType switch
            {
                CoordType.Absolute => Offset(),
                CoordType.Relative => coordDescs.TryGetValue(parameters[2], out var desc) ? desc.First(d => d.FindCoordinate(coordDescs) != null).coord + Offset() : null,
                CoordType.Between => Midpoint(),

                _ => throw new InvalidOperationException($"Unknown coord type: {coordType}"),
            };
            return coord;
        }
    }

    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    // TODO: read the puzzle at the URL above, then implement these two.
    public static long Part1(string input)
    {
        string[] lines = input.Split('\n');
        Dictionary<string, List<CoordDesc>> coordDescs = ExtractCoordDescriptions(lines);

        CoordDesc shovelDesc = coordDescs["SHOVEL"][0];
        Vector2Int shovelCoord = shovelDesc.FindCoordinate(coordDescs)!.Value;

        Console.WriteLine(shovelCoord);
        return -1;
    }

    public static long Part2(string input)
    {
        string[] lines = input.Split('\n');
        Dictionary<string, List<CoordDesc>> coordDescs = ExtractCoordDescriptions(lines);

        CoordDesc shovelDesc = coordDescs["X"][0];
        Vector2Int shovelCoord = shovelDesc.FindCoordinate(coordDescs)!.Value;

        Console.WriteLine(shovelCoord);
        return -1;
    }

    private static Dictionary<string, List<CoordDesc>> ExtractCoordDescriptions(string[] lines)
    {
        Dictionary<string, List<CoordDesc>> coordDescs = [];
        foreach (string line in lines)
        {
            string[] words = line.Split(' ');

            CoordDesc coordDesc = words[2] switch
            {
                string w when w.StartsWith('a') => new(CoordType.Absolute, words[0], words[3].Split(',')),
                string w when w.StartsWith('b') => new(CoordType.Between, words[0], words[3], words[5]),
                _ => new CoordDesc(CoordType.Relative, words[0], [.. words[2].Split(','), words[4]])
            };

            if (!coordDescs.ContainsKey(words[0]))
                coordDescs.Add(words[0], []);

            coordDescs[words[0]].Add(coordDesc);
        }

        return coordDescs;
    }
}
