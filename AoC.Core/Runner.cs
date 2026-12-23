namespace AdventOfCode.Core;

/// <summary>
/// Wires a day's <c>Part1</c>/<c>Part2</c> stubs to input reading and console
/// output. Days call <see cref="Run"/> from their one-line <c>Main</c>.
/// <see cref="Compare"/> (in <c>Benchmarking.cs</c>) additionally times
/// alternative implementations of a solved part - each variant's data
/// preparation runs untimed, only its action is measured.
/// </summary>
public static partial class Runner
{
    /// <summary>
    /// Reads the day's input (or the example input when <c>--sample</c> is
    /// passed) and prints the result of both parts. A part that throws
    /// <see cref="NotImplementedException"/> prints "not solved yet".
    /// With <c>--bench</c>, times both parts instead (see <see cref="Compare"/>).
    /// </summary>
    public static void Run<T1, T2>(string[] args, Func<string, T1> part1, Func<string, T2> part2)
    {
        if (args.Contains("--bench"))
        {
            // Baseline timing of the day's current implementations; days that
            // pit named variants against each other wire Compare into Main.
            // The delegates are wrapped as variants, so the baseline still
            // measures the part as written (parsing included).
            Compare(args, "Part 1", new DelegateVariant<T1>("current", part1));
            Compare(args, "Part 2", new DelegateVariant<T2>("current", part2));
            return;
        }

        string input = Input.Read(args.Contains("--sample"));

        Report("Part 1", part1, input);
        Report("Part 2", part2, input);
    }

    private static void Report<T>(string label, Func<string, T> solve, string input)
    {
        try
        {
            Console.WriteLine($"{label}: {solve(input)}");
        }
        catch (NotImplementedException)
        {
            Console.WriteLine($"{label}: not solved yet");
        }
    }
}
