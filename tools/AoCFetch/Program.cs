// Downloads Advent of Code puzzle inputs into DayXX/input/puzzle.txt.
//
// Usage:
//   dotnet run --project tools/AoCFetch -- 1             fetch day 1
//   dotnet run --project tools/AoCFetch -- 1 2 3        fetch several days
//   dotnet run --project tools/AoCFetch -- --all       fetch every day released so far
//   dotnet run --project tools/AoCFetch -- --year 2025 --all
//
// The session cookie is read from (in order):
//   1. the AOC_SESSION environment variable
//   2. the .aoc-session file in the repository root (gitignored)
//
// To get the cookie: log in at https://adventofcode.com, open browser
// DevTools -> Application/Storage -> Cookies, and copy the value of the
// "session" cookie.

using System.Net;
using System.Text.RegularExpressions;

int? yearOverride = null;
var dayArgs = new List<int>();
bool fetchAll = false;
int exitCode = 0;

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--all":
            fetchAll = true;
            break;
        case "--year":
            if (i + 1 < args.Length && int.TryParse(args[i + 1], out int parsedYear))
            {
                yearOverride = parsedYear;
                i++;
            }
            else
            {
                Console.Error.WriteLine("--year expects a year argument, e.g. --year 2025");
                exitCode = 2;
            }
            break;
        default:
            if (int.TryParse(args[i], out int day))
            {
                dayArgs.Add(day);
            }
            else
            {
                Console.Error.WriteLine($"Unknown argument: {args[i]}");
                exitCode = 2;
            }
            break;
    }
}

if (exitCode != 0)
{
    return exitCode;
}

string repoRoot = FindRepoRoot();
int year = yearOverride ?? DetectYear(repoRoot);

List<int> days = fetchAll
    ? Enumerable.Range(1, ReleasedDays(year)).ToList()
    : dayArgs.Distinct().OrderBy(d => d).ToList();

if (days.Count == 0)
{
    Console.Error.WriteLine(fetchAll
        ? $"No days have been released for {year} yet."
        : "Nothing to fetch. Pass day numbers (e.g. -- 1 2 3) or --all.");
    return 1;
}

if (days.Any(d => d is < 1 or > 25))
{
    Console.Error.WriteLine("Day numbers must be between 1 and 25.");
    return 1;
}

string? session = GetSessionCookie(repoRoot);
if (string.IsNullOrEmpty(session))
{
    Console.Error.WriteLine("""
        No session cookie found. Provide it either as:
          - the AOC_SESSION environment variable, or
          - a .aoc-session file in the repository root (gitignored).

        Get it by logging in at https://adventofcode.com, opening browser
        DevTools -> Application/Storage -> Cookies, and copying the value of
        the "session" cookie.
        """);
    return 1;
}

using var http = new HttpClient();
http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "AoCFetch/1.0 (Advent of Code input downloader)");
http.DefaultRequestHeaders.TryAddWithoutValidation("Cookie", $"session={session}");

int failures = 0;
for (int index = 0; index < days.Count; index++)
{
    int day = days[index];
    if (index > 0)
    {
        await Task.Delay(750); // be nice to the AoC servers when fetching many days
    }

    string url = $"https://adventofcode.com/{year}/day/{day}/input";
    try
    {
        HttpResponseMessage response = await http.GetAsync(url);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            Console.Error.WriteLine($"Day {day:D2}: not found - the puzzle has probably not been released yet.");
            failures++;
            continue;
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            Console.Error.WriteLine($"Day {day:D2}: access denied (403) - the session cookie is invalid or expired.");
            failures++;
            continue;
        }

        if (!response.IsSuccessStatusCode)
        {
            Console.Error.WriteLine($"Day {day:D2}: unexpected status {(int)response.StatusCode} from {url}");
            failures++;
            continue;
        }

        string content = await response.Content.ReadAsStringAsync();
        string targetDir = Path.Combine(repoRoot, $"Day{day:D2}", "input");
        Directory.CreateDirectory(targetDir);
        string target = Path.Combine(targetDir, "puzzle.txt");
        await File.WriteAllTextAsync(target, content);

        int lineCount = content.Split('\n').Length;
        if (content.EndsWith('\n'))
        {
            lineCount--;
        }

        Console.WriteLine($"Day {day:D2}: saved {lineCount} lines to {Path.GetRelativePath(repoRoot, target)}");
    }
    catch (HttpRequestException ex)
    {
        Console.Error.WriteLine($"Day {day:D2}: request failed - {ex.Message}");
        failures++;
    }
}

return failures == 0 ? 0 : 1;

static string FindRepoRoot()
{
    DirectoryInfo? dir = new(AppContext.BaseDirectory);
    while (dir is not null)
    {
        if (Directory.Exists(Path.Combine(dir.FullName, ".git"))
            || dir.EnumerateFiles("*.sln").Any()
            || dir.EnumerateFiles("*.slnx").Any())
        {
            return dir.FullName;
        }

        dir = dir.Parent;
    }

    throw new DirectoryNotFoundException(
        $"Could not find the repository root (no .git folder or *.sln/*.slnx file above {AppContext.BaseDirectory}).");
}

static int DetectYear(string repoRoot)
{
    Match match = Regex.Match(new DirectoryInfo(repoRoot).Name, @"(\d{4})");
    return match.Success ? int.Parse(match.Groups[1].Value) : DateTime.Now.Year;
}

static int ReleasedDays(int year)
{
    DateTime now = DateTime.Now;
    if (year < now.Year)
    {
        return 25;
    }

    return year == now.Year && now.Month == 12 ? Math.Min(now.Day, 25) : 0;
}

static string? GetSessionCookie(string repoRoot)
{
    string? cookie = Environment.GetEnvironmentVariable("AOC_SESSION");
    if (string.IsNullOrWhiteSpace(cookie))
    {
        string sessionFile = Path.Combine(repoRoot, ".aoc-session");
        if (File.Exists(sessionFile))
        {
            cookie = File.ReadAllText(sessionFile);
        }
    }

    return cookie?.Trim();
}
