using System.Numerics;
using AdventOfCode.Core;

// --- Day 3: <title> ---
// https://adventofcode.com/2026/day/3
//
// Everything around the puzzles is handled for you:
//   - Runner reads input/puzzle.txt (or input/sample.txt with --sample)
//     and prints "Part 1: ..." / "Part 2: ...".
//   - `input` passed to your parts is the file contents with trailing
//     newlines trimmed; split/parse it however the puzzle needs.
//
// Usage:
//   dotnet run --project Day03              real input
//   dotnet run --project Day03 -- --sample  example input
//   dotnet run --project Day03 -- --bench   time the implementations
//
// To pit named alternative implementations against each other, wire
// Runner.Compare into Main - see AGENTS.md ("Comparing solutions").

namespace AdventOfCode.Year2026.Day03;

internal static class Program
{
    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    public static long Part1(string input)
    {
        string[] lines = input.Split('\n');

        int width = lines[0].Length;
        int height = lines.Length;

        int squareCount = 0;

        for (int y = 0; y < height; ++y)
        {
            string line = lines[y];
            for (int x = 0; x < width; ++x)
            {
                if (line[x] != '#')
                    continue;

                // Iterate the rest of the line
                for (int k = x + 1; k < width; ++k)
                {
                    // find a potential square
                    if (line[k] != '#')
                        continue;

                    int sideLength = k - x;
                    if (y + sideLength >= height)
                        break;

                    string nextLine = lines[y + sideLength];
                    if (nextLine[x] == '#' && nextLine[k] == '#')
                        squareCount++;
                }
            }
        }

        return squareCount;
    }

    public static long Part2(string input)
    {
        string[] lines = input.Split('\n');
        string inputTrim = input.Replace("\n", "");

        int width = lines[0].Length;
        int height = lines.Length;

        int squareCount = 0;
#if DEBUG
        List<Vector4> squares = [];
#endif

        List<int> trees = [];
        for (int i = 0; i < inputTrim.Length; ++i)
            if (inputTrim[i] == '#')
                trees.Add(i);

        for (int idx = 0; idx < trees.Count; ++idx)
        {
            int i = trees[idx];

            // Iterate the rest of the grid
            for (int jdx = idx + 1; jdx < trees.Count; ++jdx)
            {
                int j = trees[jdx];

                int columnI = i % width;
                int columnJ = j % width;
                int deltaX = columnJ - columnI; // may be negative

                int rowI = i / width;
                int rowJ = j / width;
                int deltaY = rowJ - rowI; // always positive

                int offset = (deltaY * -Math.Sign(deltaX)) + (Math.Abs(deltaX) * width);
                int cornerI = i + offset;
                int cornerJ = j + offset;

                int columnCornerI = columnI + (deltaY * -Math.Sign(deltaX));
                int rowCornerI = rowI + Math.Abs(deltaX);

                int columnCornerJ = columnJ + (deltaY * -Math.Sign(deltaX));
                int rowCornerJ = rowJ + Math.Abs(deltaX);

                if (columnCornerI < 0 || columnCornerI >= width ||
                    rowCornerJ >= height)
                    continue;

                if (cornerI <= j)
                    continue;

                if (inputTrim[cornerI] == '#' && inputTrim[cornerJ] == '#')
                {
                    squareCount++;
#if DEBUG
                    Vector4 square = new(i, j, cornerI, cornerJ);
                    squares.Add(square);
                    DrawSquare(input, width, square);
#endif
                }
            }
        }

#if DEBUG
        // Check whether the same square was added multiple times, including variants
        ReportDuplicateSquares(squares);

        // Check every square and print the ones whose corners don't form a square
        ReportWrongSquares(squares, width);
#endif

        return squareCount;
    }

    private static void ReportDuplicateSquares(List<Vector4> squares)
    {
        // The same square can be stored with its corners in different orders;
        // sorting the corner positions collapses all variants into one key.
        Dictionary<string, List<Vector4>> byCorners = new();

        foreach (Vector4 square in squares)
        {
            int[] corners = [(int)square.X, (int)square.Y, (int)square.Z, (int)square.W];
            Array.Sort(corners);

            string key = string.Join(", ", corners);
            if (!byCorners.TryGetValue(key, out List<Vector4>? variants))
            {
                variants = [];
                byCorners.Add(key, variants);
            }

            variants.Add(square);
        }

        foreach ((string key, List<Vector4> variants) in byCorners)
        {
            if (variants.Count < 2)
                continue;

            Console.WriteLine($"Square (corners: {key}) added {variants.Count} times:");
            foreach (Vector4 variant in variants)
                Console.WriteLine($"  ({(int)variant.X}, {(int)variant.Y}, {(int)variant.Z}, {(int)variant.W})");
        }
    }

    private static void ReportWrongSquares(List<Vector4> squares, int width)
    {
        foreach (Vector4 square in squares)
        {
            if (IsSquare(square, width))
                continue;

            int x = (int)square.X;
            int y = (int)square.Y;
            int z = (int)square.Z;
            int w = (int)square.W;

            Console.WriteLine($"Wrong square (corners: {x}, {y}, {z}, {w}): " +
                $"({x / width},{x % width}) ({y / width},{y % width}) ({z / width},{z % width}) ({w / width},{w % width})");
        }
    }

    private static bool IsSquare(Vector4 square, int width)
    {
        int[] positions = [(int)square.X, (int)square.Y, (int)square.Z, (int)square.W];

        // Collect the six pairwise squared distances between the corner
        // positions, mapped back to grid coordinates via the row width
        int[] distances = new int[6];
        int n = 0;
        for (int a = 0; a < 4; ++a)
        {
            int rowA = positions[a] / width;
            int colA = positions[a] % width;
            for (int b = a + 1; b < 4; ++b)
            {
                int dRow = rowA - positions[b] / width;
                int dCol = colA - positions[b] % width;
                distances[n++] = dRow * dRow + dCol * dCol;
            }
        }

        Array.Sort(distances);

        // Four points form a square exactly when their pairwise squared
        // distances are four equal sides and two equal diagonals, with the
        // diagonal squared being twice the side squared
        return distances[0] > 0
            && distances[0] == distances[1]
            && distances[1] == distances[2]
            && distances[2] == distances[3]
            && distances[4] == distances[5]
            && distances[4] == 2 * distances[0];
    }

    private static void DrawSquare(string input, int size, Vector4 square, bool isValid = true)
    {
        int x = (int)square.X;
        int y = (int)square.Y;
        int z = (int)square.Z;
        int w = (int)square.W;

        HashSet<int> corners = [x, y, z, w];

        Console.WriteLine($"Square (corners: {x}, {y}, {z}, {w}):");

        string[] lines = input.Split('\n');
        for (int row = 0; row < lines.Length; ++row)
        {
            for (int col = 0; col < size; ++col)
            {
                bool isCorner = corners.Contains(row * size + col);
                if (isCorner)
                    Console.ForegroundColor = isValid ? ConsoleColor.Green : ConsoleColor.Red;

                Console.Write(lines[row][col]);

                if (isCorner)
                    Console.ResetColor();
            }

            Console.WriteLine();
        }

        // Blank line so a next draw doesn't start right below the previous grid
        Console.WriteLine();
    }
}
