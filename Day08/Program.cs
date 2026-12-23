using AdventOfCode.Core;

// --- Day 8: <title> ---
// https://adventofcode.com/2026/day/8
//
// Everything around the puzzles is handled for you:
//   - Runner reads input/puzzle.txt (or input/sample.txt with --sample)
//     and prints "Part 1: ..." / "Part 2: ...".
//   - `input` passed to your parts is the file contents with trailing
//     newlines trimmed; split/parse it however the puzzle needs.
//
// Usage:
//   dotnet run --project Day08              real input
//   dotnet run --project Day08 -- --sample  example input
//   dotnet run --project Day08 -- --bench   time the implementations
//
// To pit named alternative implementations against each other, wire
// Runner.Compare into Main - see AGENTS.md ("Comparing solutions").

namespace AdventOfCode.Year2026.Day08;

internal static class Program
{
    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    // TODO: read the puzzle at the URL above, then implement these two.
    public static string Part1(string input)
    {
        string[] lines = input.Split('\n');
        string seed = lines[0][6..]; ;
        int pwStart = int.Parse(lines[1][16..]) - 1;
        int pwLength = int.Parse(lines[2][17..]);

        string extendedSeed = seed;
        int n = 1;
        while (extendedSeed.Length < pwStart + pwLength)
        {
            extendedSeed += new string([.. extendedSeed.Substring(n - 1, n).Reverse()]);
            n++;
        }

        string pw = extendedSeed[pwStart..(pwStart + pwLength)];

        return pw;
    }

    public static string Part2(string input)
    {
        string[] lines = input.Split('\n');
        string seed = lines[0][6..]; ;
        long pwStart = int.Parse(lines[1][16..]) - 1 + 100000000000000;
        int pwLength = int.Parse(lines[2][17..]);

        long requiredAddtionalCharsStart = pwStart - seed.Length;
        int pwStartChunk = (int)Math.Ceiling((Math.Sqrt(8 * requiredAddtionalCharsStart + 1) - 1) * 0.5f);

        long requiredAddtionalCharsEnd = pwStart + pwLength - seed.Length;
        int pwEndChunk = (int)Math.Ceiling((Math.Sqrt(8 * requiredAddtionalCharsEnd + 1) - 1) * 0.5f);

        int startIdxStart = CalculateStartIdxFromChunk(pwStartChunk, seed);
        int pwOffset = (int)(pwStart - startIdxStart);

        int startIdxEnd = CalculateStartIdxFromChunk(pwEndChunk, seed);
        int pwOffset2 = (int)((pwStart + pwLength) - startIdxEnd);

        // Allocate source data and fill with seed
        char[] sourceData = new char[pwEndChunk * 2];

        for (int sourceIdx = 0; sourceIdx < seed.Length; ++sourceIdx)
            sourceData[sourceIdx] = seed[sourceIdx];

        // Generate source data
        for (int n = 1; n < pwEndChunk; ++n)
        {
            int chunkStartIdx = CalculateStartIdxFromChunk(n, seed);
            if (chunkStartIdx >= sourceData.Length)
                break;

            for (int k = 0; k < n; ++k)
            {
                int sourceIdx = chunkStartIdx + k;
                if (sourceIdx >= sourceData.Length)
                    break;

                int idx = 2 * (n - 1) - k;
                sourceData[sourceIdx] = sourceData[idx];
            }
        }

        char[] pwStartChunkSegment = CalculateChunk(pwStartChunk, sourceData);
        char[] pwEndChunkSegment = CalculateChunk(pwEndChunk, sourceData);

        char[] currentChunkSegment = pwStartChunkSegment;
        char[] result = new char[pwLength];
        for (int i = 0; i < pwLength; ++i)
        {
            int offset = pwOffset + i;
            if (offset >= pwStartChunk)
            {
                pwOffset = -i;
                offset = 0;
                currentChunkSegment = pwEndChunkSegment;
            }

            result[i] = currentChunkSegment[offset];
        }

        return new string(result);
    }

    private static int CalculateStartIdxFromChunk(int n, string seed)
    {
        return seed.Length + ((n - 1) * n) / 2;
    }

    private static char[] CalculateChunk(int k, char[] prefix)
    {
        char[] result = new char[k];

        for (int i = 0; i < k; ++i)
        {
            int chunkStartIdx = k - 1;
            int chunkEndIdx = chunkStartIdx + k - 1;
            result[i] = prefix[chunkEndIdx - i];
        }

        return result;
    }
}
