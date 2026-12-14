using System.Text.RegularExpressions;

namespace AdventOfCode.Core;

/// <summary>
/// Finds and reads the current day's input file.
/// </summary>
internal static class Input
{
    /// <summary>
    /// Reads <c>input/sample.txt</c> or <c>input/puzzle.txt</c> (depending on
    /// <paramref name="useSample"/>), with trailing newlines trimmed.
    /// Exits with code 1 and a hint if the file is missing.
    /// </summary>
    public static string Read(bool useSample)
    {
        string fileName = useSample ? "sample.txt" : "puzzle.txt";

        string? path = null;
        if (File.Exists(Path.Combine("input", fileName)))
        {
            // The working directory is the day project (the dotnet run default).
            path = Path.Combine("input", fileName);
        }
        else
        {
            // Fall back to walking up from the executable, so the built binary
            // works no matter where it is started from.
            DirectoryInfo? dir = new(AppContext.BaseDirectory);
            while (dir is not null)
            {
                string candidate = Path.Combine(dir.FullName, "input", fileName);
                if (File.Exists(candidate))
                {
                    path = candidate;
                    break;
                }

                dir = dir.Parent;
            }
        }

        if (path is null)
        {
            Console.Error.WriteLine($"Could not find input/{fileName}.");
            if (useSample)
            {
                Console.Error.WriteLine("Expected the puzzle's example input in the day's input folder.");
            }
            else
            {
                string day = DayNumber() is string d ? $" -- {d}" : " -- <day>";
                Console.Error.WriteLine($"Fetch it first: dotnet run --project tools/AoCFetch{day}");
            }

            Environment.Exit(1);
        }

        return File.ReadAllText(path).TrimEnd('\r', '\n');
    }

    private static string? DayNumber()
    {
        DirectoryInfo? dir = new(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Regex.IsMatch(dir.Name, @"^Day\d{1,2}$"))
            {
                return Regex.Match(dir.Name, @"\d+").Value;
            }

            dir = dir.Parent;
        }

        return null;
    }
}
