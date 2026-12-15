using System.Diagnostics;
using System.Globalization;

namespace AdventOfCode.Core;

/// <summary>
/// The timing side of the runner: <see cref="Compare"/> measures named
/// solution variants of one part against the same input so alternative
/// approaches can be compared side by side.
/// </summary>
public static partial class Runner
{
    private const int DefaultTimedRuns = 5;

    /// <summary>
    /// Compares named solution variants for one part. Each variant runs once
    /// untimed as a warmup (which also records the expected result; variants
    /// that throw <see cref="NotImplementedException"/> are skipped), then
    /// <c>--runs</c> interleaved timed rounds (default 5) are measured. Prints
    /// median/min/mean time auto-scaled to the best unit (ns, µs, ms, s; plus
    /// timer cycles for the median), average allocation, and the result per
    /// variant, and flags variants that
    /// disagree on the result. Honors <c>--sample</c>
    /// and <c>--runs N</c>.
    /// </summary>
    public static void Compare<T>(string[] args, string label, params (string Name, Func<string, T> Solve)[] variants)
    {
        if (variants.Length == 0)
        {
            throw new ArgumentException("Name at least one variant to compare.", nameof(variants));
        }

        bool useSample = args.Contains("--sample");
        string input = Input.Read(useSample);
        int runs = TimedRuns(args);
        string inputKind = useSample ? "sample" : "puzzle";
        double nsPerCycle = 1_000_000_000.0 / Stopwatch.Frequency;

        Console.WriteLine($"{label} ({inputKind} input, {runs} timed runs per variant, 1 cycle = {nsPerCycle:0.###} ns)");

        // Warmup round: JIT-compiles every variant and records the expected result.
        var solved = new List<(string Name, Func<string, T> Solve)>();
        var expected = new List<T>();
        foreach ((string name, Func<string, T> solve) in variants)
        {
            try
            {
                expected.Add(solve(input));
                solved.Add((name, solve));
            }
            catch (NotImplementedException)
            {
                Console.WriteLine($"  {name}: not solved yet, skipped");
            }
        }

        if (solved.Count == 0)
        {
            return;
        }

        WarnOnDisagreement(label, solved, expected);

        long[][] ticks = new long[solved.Count][];
        long[][] allocations = new long[solved.Count][];
        for (int i = 0; i < solved.Count; i++)
        {
            ticks[i] = new long[runs];
            allocations[i] = new long[runs];
        }

        bool changedResult = false;

        // Interleaved rounds keep machine noise (clock drift, background load)
        // from favoring whichever variant happens to run first.
        for (int round = 0; round < runs; round++)
        {
            for (int i = 0; i < solved.Count; i++)
            {
                long allocBefore = GC.GetTotalAllocatedBytes(true);
                long start = Stopwatch.GetTimestamp();
                T result = solved[i].Solve(input);
                long stop = Stopwatch.GetTimestamp();

                ticks[i][round] = stop - start;
                allocations[i][round] = GC.GetTotalAllocatedBytes(true) - allocBefore;

                if (!EqualityComparer<T>.Default.Equals(result, expected[i]))
                {
                    changedResult = true;
                }
            }
        }

        if (changedResult)
        {
            Console.Error.WriteLine($"warning: {label} results changed between runs - the numbers below may be unreliable");
        }

        PrintComparison(solved, expected, ticks, allocations);
    }

    private static void WarnOnDisagreement<T>(
        string label,
        List<(string Name, Func<string, T> Solve)> solved,
        List<T> expected)
    {
        var disagreements = new List<string>();
        for (int i = 1; i < solved.Count; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(expected[i], expected[0]))
            {
                disagreements.Add($"{solved[i].Name} -> {expected[i]}");
            }
        }

        if (disagreements.Count > 0)
        {
            Console.Error.WriteLine(
                $"warning: {label} variants disagree on the result ({solved[0].Name} -> {expected[0]}): {string.Join(", ", disagreements)}");
        }
    }

    private static void PrintComparison<T>(
        List<(string Name, Func<string, T> Solve)> solved,
        List<T> expected,
        long[][] ticks,
        long[][] allocations)
    {
        double[] medians = new double[solved.Count];
        long[] mins = new long[solved.Count];
        double[] means = new double[solved.Count];
        for (int i = 0; i < solved.Count; i++)
        {
            medians[i] = Median(ticks[i].Select(t => (double)t).ToArray());
            mins[i] = ticks[i].Min();
            means[i] = ticks[i].Average();
        }

        int nameWidth = solved.Max(v => v.Name.Length);
        for (int i = 0; i < solved.Count; i++)
        {
            Console.WriteLine(
                $"  {solved[i].Name.PadRight(nameWidth)}  " +
                $"median {FormatDuration(medians[i])} ({FormatCycles(medians[i])})   " +
                $"min {FormatDuration(mins[i])}   " +
                $"mean {FormatDuration(means[i])}   " +
                $"alloc {FormatBytes((long)allocations[i].Average())}   " +
                $"result {expected[i]}");
        }

        if (solved.Count < 2)
        {
            return;
        }

        int fastest = 0;
        int slowest = 0;
        for (int i = 1; i < solved.Count; i++)
        {
            if (medians[i] < medians[fastest])
            {
                fastest = i;
            }

            if (medians[i] > medians[slowest])
            {
                slowest = i;
            }
        }

        double ratio = medians[slowest] / medians[fastest];
        if (ratio >= 1.05)
        {
            Console.WriteLine($"  fastest: {solved[fastest].Name} - {ratio.ToString("0.00", CultureInfo.InvariantCulture)}x faster than the slowest (by median)");
        }
        else
        {
            Console.WriteLine("  all variants are within noise of each other (by median)");
        }
    }

    private static int TimedRuns(string[] args)
    {
        int index = Array.FindIndex(args, a => a == "--runs");
        if (index < 0)
        {
            return DefaultTimedRuns;
        }

        string? value = index + 1 < args.Length ? args[index + 1] : null;
        if (value is null || !int.TryParse(value, out int runs) || runs < 1)
        {
            Console.Error.WriteLine($"warning: ignoring invalid --runs value '{value}', using {DefaultTimedRuns} runs");
            return DefaultTimedRuns;
        }

        return runs;
    }

    private static double Median(double[] values)
    {
        double[] sorted = values.ToArray();
        Array.Sort(sorted);
        int mid = sorted.Length / 2;
        return sorted.Length % 2 == 1 ? sorted[mid] : (sorted[mid - 1] + sorted[mid]) / 2.0;
    }

    private static string FormatDuration(double ticks)
    {
        double ns = ticks * 1_000_000_000.0 / Stopwatch.Frequency;

        // Largest unit that keeps the value at or above 1, capped at seconds.
        if (ns < 1_000)
        {
            return $"{ns:N0} ns";
        }

        if (ns < 1_000_000)
        {
            return $"{ns / 1_000:0.##} µs";
        }

        if (ns < 1_000_000_000)
        {
            return $"{ns / 1_000_000:0.##} ms";
        }

        return $"{ns / 1_000_000_000:0.##} s";
    }

    private static string FormatCycles(double ticks)
    {
        return ((long)Math.Round(ticks)).ToString("N0", CultureInfo.InvariantCulture) + " cycles";
    }

    private static string FormatBytes(long bytes)
    {
        double kb = bytes / 1024.0;
        return kb < 1024 ? $"{kb:0.0} KB" : $"{kb / 1024.0:0.0} MB";
    }
}
