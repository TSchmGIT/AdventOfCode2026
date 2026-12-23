# Advent of Code 2026

Solutions for [Advent of Code 2026](https://adventofcode.com/2026) in C# (.NET 11).

## Layout

| Path | Purpose |
| --- | --- |
| `Day01/`, `Day02/`, ... | One thin console project per day — you only write `Part1`/`Part2` |
| `AoC.Core/` | Shared runner: input reading + result output for every day |
| `DayXX/input/sample.txt` | The puzzle's example input (committed) |
| `DayXX/input/puzzle.txt` | Your real input (fetched, gitignored) |
| `tools/AoCFetch/` | Downloads puzzle inputs using your session cookie |
| `new-day.ps1` | Creates a new day from the Day01 template |
| `AdventOfCode2026.slnx` | Solution tying all day projects together |
| `Directory.Build.props` | Shared MSBuild settings for all projects |

## Quick start

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/download).

1. **Set up your session cookie** (needed to download inputs):
   log in at [adventofcode.com](https://adventofcode.com), open browser DevTools →
   Application/Storage → Cookies → `https://adventofcode.com`, and copy the value of the
   `session` cookie. Then either:
   - create a `.aoc-session` file in the repo root containing that value (gitignored), or
   - set the `AOC_SESSION` environment variable.

2. **Fetch an input and run the day:**

   ```powershell
   dotnet run --project tools/AoCFetch -- 1     # download day 1's input
   dotnet run --project Day01                   # solve with the real input
   dotnet run --project Day01 -- --sample       # solve with the example input
   ```

   `--all` fetches every day released so far:

   ```powershell
   dotnet run --project tools/AoCFetch -- --all
   ```

## Adding a new day

```powershell
./new-day.ps1 2
```

This copies the `Day01` template to `Day02/`, wires it into the solution, and reminds you
to fetch the input. (Or copy `Day01` manually and rename.)

## Comparing solution performance

Every day has a `--bench` option (and a matching debug profile, `Day01 (bench)`):
it times the current implementations, reporting median/min/mean time in
nanoseconds (plus timer cycles for the median), allocation, and result per part. To pit named alternative implementations against each other,
add each implementation to the day's project as a `BenchVariant<T>` class —
a `Prepare` method for data preparation (untimed) and a `Run` method for the
timed action — and wire `Runner.Compare` into its
`Main` (the pattern is documented in `AGENTS.md`, "Comparing solutions"):

```powershell
dotnet run --project Day01 -- --bench            # real input
dotnet run --project Day01 -- --bench --sample   # example input
```

## Notes

- Puzzle inputs are gitignored so the repo stays clean; re-fetch them anytime with
  `AoCFetch`. Remove the `**/input/puzzle.txt` line from `.gitignore` if you would rather
  commit your inputs.
- The session cookie is personal — never commit `.aoc-session`.
