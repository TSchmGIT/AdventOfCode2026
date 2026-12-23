# AGENTS.md

Guidance for AI coding agents working in this repository.

## What this is

Advent of Code 2026 solutions in C# (.NET 11). Puzzles come from
<https://adventofcode.com/2026>; each day has two parts, and part 2 only becomes
visible on the website after part 1 has been submitted with a correct answer.

## Layout

| Path | Purpose |
| --- | --- |
| `DayXX/` | One thin console project per day (`Day01`, `Day02`, ...) — you only write `Part1`/`Part2` |
| `DayXX/input/sample.txt` | The puzzle's example input (committed) |
| `DayXX/input/puzzle.txt` | Real input, fetched via AoCFetch (gitignored) |
| `DayXX/Properties/launchSettings.json` | Visual Studio debug profiles (real input + `(sample)` variant) |
| `AoC.Core/` | Shared day runner: input reading + result output; every day references it |
| `tools/AoCFetch/` | Downloads puzzle inputs using the user's session cookie |
| `new-day.ps1` | Creates a new day from the Day01 template and adds it to the solution |
| `AdventOfCode2026.slnx` | Solution file (new XML `.slnx` format, not classic `.sln`) |
| `Directory.Build.props` | Shared MSBuild settings: `net11.0`, nullable, implicit usings |

## Commands

```powershell
dotnet build                                          # build everything (must stay warning-free)
dotnet run --project Day01                             # solve day 1 with the real input
dotnet run --project Day01 -- --sample                 # solve day 1 with the example input
dotnet run --project tools/AoCFetch -- 1               # fetch day 1 input
dotnet run --project tools/AoCFetch -- --all           # fetch every released day
./new-day.ps1 2                                        # scaffold Day02 from the template
```

App arguments must come after `--` (`dotnet run --project X -- <args>`); anything
after `--` is passed to the app, not to `dotnet run`.

## Conventions

- **Days are independent.** No cross-project references between `DayXX` projects —
  each day must stay copyable via `new-day.ps1`. Every day references the shared
  `AoC.Core` library (`../AoC.Core/AoC.Core.csproj`, a relative path that survives
  copies); all input reading and output lives there, never in a day.
- **Day shape:** `Program.cs` is a thin stub — a one-line `Main` calling
  `Runner.Run(args, Part1, Part2)` plus `public static Part1(string input)` /
  `Part2(string input)`, where `input` is the raw file contents with trailing
  newlines trimmed. Keep that shape so `new-day.ps1` copies keep working.
- **New days:** always use `./new-day.ps1 N` (it renames, fixes namespaces/comments,
  and runs `dotnet sln add`). Don't hand-copy folders or edit the `.slnx` manually.
- **Do not set `TargetFramework` per project** — it comes from `Directory.Build.props`.
- **Commits:** conventional commit style (`feat:`, `fix:`, `docs:`, `chore:`), one
  logical change per commit.

## Comparing solutions

Every day has a `--bench` option — and a matching debug profile
("Day01 (bench)") next to the real/sample profiles. Without any wiring it
times the current `Part1`/`Part2` as a baseline; a part is a monolith taking
the raw string, so that baseline includes parsing. To pit named alternative
implementations against each other, give each implementation its own class
deriving from `BenchVariant<T>` (in the day's project, e.g. next to
`Program.cs`) and wire `Runner.Compare` into `Main`:

```csharp
public static void Main(string[] args)
{
    if (args.Contains("--bench"))
    {
        // One instance per implementation; call Compare once per part to compare.
        Runner.Compare(args, "Part 1", new Current(), new Alternative());
        return;
    }

    Runner.Run(args, Part1, Part2);
}
```

Each variant class splits its work in two, and neither method takes a
parameter — the framework cannot know the data format a part needs — so the
prepared data lives in fields:

- `Prepare()` turns the raw `Input` string into whatever the implementation
  works on (split/parse/build structures). It is never timed: it runs
  untimed once before the warmup and again before every timed round, so
  string input processing stays out of the numbers.
- `Run()` performs the action on the prepared data and returns the result.
  Only `Run` is timed, and only `Run`'s allocations are counted.

```csharp
sealed class Current : BenchVariant<long>
{
    long[] numbers = [];

    // String input processing lives here - untimed.
    public override void Prepare() => numbers = Input.Split('\n').Select(long.Parse).ToArray();

    // The timed action - no parameters, works on the prepared data.
    public override long Run() => numbers.Length;
}
```

A variant's `Name` defaults to its type name; override it for a shorter
label.

Then run it like any other day (arguments after `--`):

```powershell
dotnet run --project Day01 -- --bench            # real input
dotnet run --project Day01 -- --bench --sample   # example input
dotnet run --project Day01 -- --bench --runs 10  # timed rounds per variant (default 5)
```

`Runner.Compare` (in `AoC.Core`) warms up every variant untimed
(`Prepare` + `Run`, which records the expected result), then runs interleaved
timed rounds measuring `Run` only - `Prepare` re-runs untimed before each
round, so every timed run starts from freshly prepared data - and prints
median/min/mean time auto-scaled to the best unit (ns, µs, ms, s — plus
timer cycles for the median), average allocation of the timed action, and
the result per variant; variants that
disagree on the result are flagged. The day
template stays a thin stub: the baseline path needs no wiring, only variant
comparison does. Timings close to timer resolution (very fast parts) are
noise; prefer the median over single runs.

## Hard rules

- **Never implement puzzle solutions in code.** The restriction is code only: the user
  writes every puzzle solution, always. No puzzle logic in `Part1`/`Part2` or anywhere
  else, and no helper code whose purpose is to compute an answer. The agent's lane is
  the minimal scaffold around it: input reading, runners, tooling, build hygiene.
- **Hints are allowed.** The agent may fetch and read puzzle descriptions and inputs,
  discuss the problem, and give hints or reasoning about how to approach a puzzle —
  including reasoning toward the answer. What stays off-limits is turning any of that
  into solution code; the user writes it.
- **Never commit secrets or inputs.** `.aoc-session` (the AoC session cookie) and
  `**/input/puzzle.txt` are gitignored for a reason. Do not force-add them, and do
  not print cookie contents in logs or output.
- **Be polite to adventofcode.com.** AoCFetch already delays 750 ms between requests;
  don't add retry loops or parallel fetches. Fetching makes real network requests —
  only run it when the user asks or when solving a day requires it.
- **Don't invent part 2.** The part 2 puzzle text is hidden until part 1 is submitted.
  If part 2 is needed, ask the user to paste the puzzle text or the expected result.
  The part 1 text is public and can be fetched from the day's page.

## Verifying changes

- `dotnet build` must succeed with 0 warnings and 0 errors.
- Validate a day against its sample input: the puzzle page states the expected sample
  result; run with `-- --sample` and compare.
- There is no test project yet — running the day against `sample.txt` is the check.
