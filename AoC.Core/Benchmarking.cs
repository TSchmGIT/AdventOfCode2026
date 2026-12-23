using System.Diagnostics;
using System.Globalization;

namespace AdventOfCode.Core;

/// <summary>
/// One named implementation that <see cref="Runner.Compare"/> times. A variant
/// splits its work in two, and neither method takes parameters - the framework
/// cannot know the data format a part needs - so implementations keep their
/// prepared data in fields: <see cref="Prepare"/> turns the raw
/// <see cref="Input"/> into whatever the implementation works on (splitting,
/// parsing, building structures) and is never timed; <see cref="Run"/>
/// performs the actual action on that data and is the only part measured.
/// String input processing therefore never lands in the benchmark numbers.
/// </summary>
public abstract class BenchVariant<T>
{
    /// <summary>
    /// Name shown in the comparison output; defaults to the type name.
    /// </summary>
    public virtual string Name => GetType().Name;

    /// <summary>
    /// The raw input file contents (trailing newlines trimmed). Set by
    /// <see cref="Runner.Compare"/> before <see cref="Prepare"/> is called.
    /// </summary>
    public string Input { get; set; } = string.Empty;

    /// <summary>
    /// Data preparation: process <see cref="Input"/> into whatever
    /// <see cref="Run"/> needs. Never timed - it runs once before the warmup
    /// and again untimed before every timed run.
    /// </summary>
    public abstract void Prepare();

    /// <summary>
    /// The timed action: performs the part's work on the prepared data and
    /// returns its result. Takes no parameters - the framework cannot know
    /// the data format a part needs.
    /// </summary>
    public abstract T Run();
}

/// <summary>
/// The timing side of the runner: <see cref="Compare"/> measures named
/// solution variants of one part against the same input so alternative
/// approaches can be compared side by side. Only each variant's
/// <see cref="BenchVariant{T}.Run"/> is timed; its
/// <see cref="BenchVariant{T}.Prepare"/> (the string input processing) runs
/// untimed before every measured run.
/// </summary>
public static partial class Runner
{
    private const int DefaultTimedRuns = 5;

    /// <summary>
    /// Compares named solution variants for one part. Each variant is warmed
    /// up once untimed - <see cref="BenchVariant{T}.Prepare"/> followed by
    /// <see cref="BenchVariant{T}.Run"/>, which records the expected result
    /// (variants that throw <see cref="NotImplementedException"/> are
    /// skipped) - then <c>--runs</c> interleaved timed rounds (default 5)
    /// measure <see cref="BenchVariant{T}.Run"/> only; every round re-runs
    /// <see cref="BenchVariant{T}.Prepare"/> untimed first so each measured
    /// run starts from freshly prepared data. Prints median/min/mean time
    /// auto-scaled to the best unit (ns, µs, ms, s; plus timer cycles for the
    /// median), average allocation of the timed action, and the result per
    /// variant, and flags variants that disagree on the result. Honors
    /// <c>--sample</c> and <c>--runs N</c>.
    /// </summary>
    public static void Compare<T>(string[] args, string label, params BenchVariant<T>[] variants)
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

        // Warmup round: runs Prepare + Run untimed per variant, JIT-compiles
        // both, and records the expected result.
        var solved = new List<BenchVariant<T>>();
        var expected = new List<T>();
        foreach (BenchVariant<T> variant in variants)
        {
            variant.Input = input;
            try
            {
                variant.Prepare();
                expected.Add(variant.Run());
                solved.Add(variant);
            }
            catch (NotImplementedException)
            {
                Console.WriteLine($"  {variant.Name}: not solved yet, skipped");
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
        // from favoring whichever variant happens to run first. Prepare stays
        // untimed: only Run is measured, and every measured run starts from
        // freshly prepared data.
        for (int round = 0; round < runs; round++)
        {
            for (int i = 0; i < solved.Count; i++)
            {
                solved[i].Prepare();

                long allocBefore = GC.GetTotalAllocatedBytes(true);
                long start = Stopwatch.GetTimestamp();
                T result = solved[i].Run();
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

    /// <summary>
    /// Wraps a plain <c>Func&lt;string, T&gt;</c> - the day's <c>Part1</c>/<c>Part2</c>
    /// baseline - as a variant. The delegate receives the raw string when
    /// <see cref="Run"/> is called, so the baseline still includes input
    /// parsing; split a part into Prepare/Run to time the action alone.
    /// </summary>
    private sealed class DelegateVariant<T> : BenchVariant<T>
    {
        private readonly string name;
        private readonly Func<string, T> solve;

        public DelegateVariant(string name, Func<string, T> solve)
        {
            this.name = name;
            this.solve = solve;
        }

        public override string Name => name;

        public override void Prepare()
        {
            // The delegate takes the raw string when Run is called; nothing to prepare.
        }

        public override T Run() => solve(Input);
    }

    private static void WarnOnDisagreement<T>(
        string label,
        List<BenchVariant<T>> solved,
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
        List<BenchVariant<T>> solved,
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
