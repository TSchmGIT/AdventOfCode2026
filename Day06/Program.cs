using AdventOfCode.Core;

// --- Day 6: <title> ---
// https://adventofcode.com/2026/day/6
//
// Everything around the puzzles is handled for you:
//   - Runner reads input/puzzle.txt (or input/sample.txt with --sample)
//     and prints "Part 1: ..." / "Part 2: ...".
//   - `input` passed to your parts is the file contents with trailing
//     newlines trimmed; split/parse it however the puzzle needs.
//
// Usage:
//   dotnet run --project Day06              real input
//   dotnet run --project Day06 -- --sample  example input
//   dotnet run --project Day06 -- --bench   time the implementations
//
// To pit named alternative implementations against each other, wire
// Runner.Compare into Main - see AGENTS.md ("Comparing solutions").

namespace AdventOfCode.Year2026.Day06;

using AdjacencyDict = Dictionary<long, List<long>>;
using DistanceDict = Dictionary<long, int>;

internal static class Program
{
    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    // TODO: read the puzzle at the URL above, then implement these two.
    public static long Part1(string input)
    {
        string[] lines = input.Split('\n');
        AdjacencyDict adjacency = GenerateAdjacencyList(lines);
        int size = (int)Math.Sqrt(adjacency.Count);

        List<long> corners = [.. adjacency.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).Order()];

        long corner1 = corners[0];
        DistanceDict corner1Distances = BfsDistances(adjacency, corner1);
        long corner2 = corners.First(c => corner1Distances[c] == size - 1);
        DistanceDict corner2Distances = BfsDistances(adjacency, corner2);

        long[][] grid = GenerateGrid(adjacency, size, corner1Distances, corner2Distances);

        return grid[size / 2][size / 2];
    }

    public static long Part2(string input)
    {
        string[] lines = input.Split('\n');
        AdjacencyDict adjacency = GenerateAdjacencyList(lines);
        int size = (int)Math.Sqrt(adjacency.Count);

        List<long> corners = [.. adjacency.Where(kv => kv.Value.Count == 2).Select(kv => kv.Key).Order()];

        long corner1 = corners[0];
        DistanceDict corner1Distances = BfsDistances(adjacency, corner1);
        long corner2 = corners.First(c => corner1Distances[c] == size - 1);
        DistanceDict corner2Distances = BfsDistances(adjacency, corner2);

        long[][] grid = GenerateGrid(adjacency, size, corner1Distances, corner2Distances);



        Vector2Int c1 = CalculateCoordinate(1, size, corner1Distances, corner2Distances);

        static bool checkOrientation(Vector2Int a, Vector2Int b, Vector2Int c)
        {
            // Sample: 1 => 11,20, 2 => 10,22, 3 => 12,20
            // 1->2 = (-1, 2), 1->3 = (1, 0)

            // Puzzle: 1 => 47,30, 2 => 29,59, 3 => 56,35
            // 1->2 = (-18, 29), 1->3 = (9, 5)
            Vector2Int d1 = new(-18, 29);
            Vector2Int d2 = new(9, 5);

            Vector2Int ba = b - a;
            Vector2Int ca = c - a;

            return ba.X == d1.X && ba.Y == d1.Y && ca.X == d2.X && ca.Y == d2.Y;
        }

        for (int b = 0; b < 2; ++b)
        {
            bool flipped = b == 1;
            for (int i = 0; i < 3; ++i)
            {
                // Iterate all rotations
                // 0
                Vector2Int c2 = CalculateCoordinate(2, size, corner1Distances, corner2Distances);
                Vector2Int c3 = CalculateCoordinate(3, size, corner1Distances, corner2Distances);
                if (checkOrientation(c1, c2, c3))
                {
                    Vector2Int coords = CalculateCoordinate(2026, size, corner1Distances, corner2Distances);
                    coords += new Vector2Int(47, 30) - CalculateCoordinate(1, size, corner1Distances, corner2Distances);
                    Console.WriteLine($"{coords.X},{coords.Y}");
                    return -1;
                }


                // 90

                // 180

                // 270
            }
        }


        return -1;
    }

    private static AdjacencyDict GenerateAdjacencyList(string[] lines)
    {
        AdjacencyDict adjacency = [];

        for (int i = 0; i < lines.Length; ++i)
        {
            string[] parts = lines[i].Split('-');

            long number = long.Parse(parts[0]);

            string connectionsPart = parts[1];
            string[] connections = connectionsPart.Split(',');

            for (int j = 0; j < connections.Length; ++j)
            {
                long otherNumber = long.Parse(connections[j]);
                AddEdge(number, otherNumber, adjacency);
                AddEdge(otherNumber, number, adjacency);
            }
        }

        return adjacency;
    }

    private static void AddEdge(long a, long b, AdjacencyDict adjacency)
    {
        if (!adjacency.TryGetValue(a, out var list))
            adjacency[a] = list = [];
        list.Add(b);
    }

    private static long[][] GenerateGrid(AdjacencyDict adjacency, int size, DistanceDict corner1Distances, DistanceDict corner2Distances)
    {

        // Generate an empty grid of size x size
        long[][] grid = new long[size][];
        for (int i = 0; i < grid.Length; ++i)
            grid[i] = new long[size];

        foreach ((long value, _) in adjacency)
        {
            Vector2Int c = CalculateCoordinate(value, size, corner1Distances, corner2Distances);
            grid[c.X][c.Y] = value;
        }

        return grid;
    }

    private static void dfs(long value, AdjacencyDict adjacency, HashSet<long> closedSet, List<long> foundCorners)
    {
        if (foundCorners.Count >= 2)
            return;

        closedSet.Add(value);

        foreach (long neighbor in adjacency[value])
        {
            if (closedSet.Contains(neighbor))
                continue;

            if (adjacency[neighbor].Count == 2)
            {
                foundCorners.Add(neighbor);
                break;
            }

            if (adjacency[neighbor].Count == 3)
                dfs(neighbor, adjacency, closedSet, foundCorners);
        }
    }

    private static DistanceDict BfsDistances(AdjacencyDict adjacency, long start)
    {
        var dist = new Dictionary<long, int> { [start] = 0 };
        var queue = new Queue<long>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            long u = queue.Dequeue();
            foreach (long v in adjacency[u])
            {
                if (!dist.ContainsKey(v))
                {
                    dist[v] = dist[u] + 1;
                    queue.Enqueue(v);
                }
            }
        }

        return dist;
    }

    private static Vector2Int CalculateCoordinate(long value, int size, DistanceDict a, DistanceDict b)
    {
        int r = (a[value] + b[value] - (size - 1)) / 2;
        int c = a[value] - r;
        return new(c, r);
    }
}
