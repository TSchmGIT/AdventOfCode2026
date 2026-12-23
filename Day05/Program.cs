using AdventOfCode.Core;

// --- Day 5: <title> ---
// https://adventofcode.com/2026/day/5
//
// Everything around the puzzles is handled for you:
//   - Runner reads input/puzzle.txt (or input/sample.txt with --sample)
//     and prints "Part 1: ..." / "Part 2: ...".
//   - `input` passed to your parts is the file contents with trailing
//     newlines trimmed; split/parse it however the puzzle needs.
//
// Usage:
//   dotnet run --project Day05              real input
//   dotnet run --project Day05 -- --sample  example input
//   dotnet run --project Day05 -- --bench   time the implementations
//
// To pit named alternative implementations against each other, wire
// Runner.Compare into Main - see AGENTS.md ("Comparing solutions").

namespace AdventOfCode.Year2026.Day05;

internal static class Program
{
    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    private enum CommandType
    {
        Multiply,
        Divide,
        Octal,
        Backspace,
        Append,
        Replace
    }

    private class Command
    {
        public CommandType commandType;
        public List<long> parameters = [];

        public Command(CommandType commandType, params long[] parameters)
        {
            this.commandType = commandType;
            this.parameters = [.. parameters];
        }

        public long Execute(long input)
        {
            return commandType switch
            {
                CommandType.Multiply => Multiply(input, parameters[0]),
                CommandType.Divide => Divide(input, parameters[0]),
                CommandType.Octal => ToOctal(input),
                CommandType.Backspace => Backspace(input),
                CommandType.Append => AppendDigit(input, parameters[0].ToString()[0]),
                CommandType.Replace => ReplaceDigit(input, parameters[0].ToString()[0], parameters[1].ToString()[0]),
                _ => throw new NotImplementedException(),
            };
        }
    }

    // TODO: read the puzzle at the URL above, then implement these two.
    public static long Part1(string input)
    {
        List<Command> commands = ExtractCommands(input);

        HashSet<long> possibleResults = [];

        Command[] cmds = [.. commands];
        for (int i = 0; i < cmds.Length; ++i)
        {
            Command cmd1 = cmds[i];
            long result1 = cmd1.Execute(0);
            possibleResults.Add(result1);

            for (int j = 0; j < cmds.Length; ++j)
            {
                Command cmd2 = cmds[j];
                long result2 = cmd2.Execute(result1);
                possibleResults.Add(result2);

                for (int k = 0; k < cmds.Length; ++k)
                {
                    Command cmd3 = cmds[k];
                    long result3 = cmd3.Execute(result2);
                    possibleResults.Add(result3);
                }
            }
        }

        List<long> resultList = [.. possibleResults];
        resultList.Sort();
        long result = resultList.Sum();

        return result;
    }

    public static long Part2(string input)
    {
        List<Command> commands = ExtractCommands(input);

        bool[] closedSet = new bool[10000];

        dfs(0, commands, closedSet);

        long sum = 0;
        for (int i = 0; i < closedSet.Length; ++i)
            sum += closedSet[i] ? i : 0;

        return sum;
    }

    // Do dfs
    private static void dfs(long value, List<Command> commands, bool[] closedSet)
    {
        if (value > 9999 || closedSet[value])
            return;

        closedSet[value] = true;
        foreach (Command cmd in commands)
        {
            long newValue = cmd.Execute(value);
            dfs(newValue, commands, closedSet);
        }
    }

    // [*A] - multiply the displayed value by A.
    public static long Multiply(long value, long factor) => value * factor;

    // [/A] - divide the displayed value by A, rounded down.
    public static long Divide(long value, long divisor) => value / divisor;

    // [oct] - replace the value with the digits of its octal representation.
    public static long ToOctal(long value) => long.Parse(Convert.ToString(value, 8));

    // [bksp] - remove the rightmost digit of the displayed value.
    public static long Backspace(long value) => value >= 10 ? long.Parse(value.ToString()[..^1]) : 0;

    // [A] - append digit A to the displayed value.
    public static long AppendDigit(long value, char digit) => long.Parse(value.ToString() + digit);

    // [A->B] - replace every instance of digit A with digit B.
    public static long ReplaceDigit(long value, char from, char to) => long.Parse(value.ToString().Replace(from, to));

    private static List<Command> ExtractCommands(string input)
    {
        var commandStrings = input.Split(' ');

        List<Command> commands = [];
        foreach (string command in commandStrings)
        {
            string trimmedCmd = command[1..^1];

            Command cmd = trimmedCmd[0] switch
            {
                char s when s == '*' => new(CommandType.Multiply, long.Parse(trimmedCmd[1..])),
                char s when s == '/' => new(CommandType.Divide, long.Parse(trimmedCmd[1..])),
                char s when s == 'o' => new(CommandType.Octal), // oct
                char s when s == 'b' => new(CommandType.Backspace), // bksp
                char s when char.IsNumber(s) && trimmedCmd.Length >= 4 && trimmedCmd[1] == '-' => new(CommandType.Replace, long.Parse(trimmedCmd[0].ToString()), long.Parse(trimmedCmd[3].ToString())),
                char s when char.IsNumber(s) => new(CommandType.Append, long.Parse(trimmedCmd)),
                _ => throw new InvalidOperationException($"Unknown button '{command}'.")
            };

            commands.Add(cmd);
        }

        return commands;
    }
}
