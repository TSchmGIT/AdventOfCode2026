<#
.SYNOPSIS
    Creates a new day folder from the Day01 template and wires it into the solution.

.DESCRIPTION
    Builds a fresh DayXX project from only the structural template files: the
    project file, a blank Program.cs stub, and the launch settings. Build output
    (bin/obj), IDE user files (*.user), and day-specific input (input/sample.txt,
    input/puzzle.txt) are never copied. Program.cs always starts as an
    unimplemented Part1/Part2 stub, even if Day01 currently holds a solution.

    After scaffolding it prompts for the puzzle's example input (which can't be
    fetched automatically) and saves it to input/sample.txt; enter SKIP to add
    that later.

.EXAMPLE
    ./new-day.ps1 2
    ./new-day.ps1 -Day 14
#>
param(
    [Parameter(Position = 0, Mandatory = $true)]
    [int]$Day
)

$ErrorActionPreference = 'Stop'

$solution = Get-ChildItem -File | Where-Object { $_.Name -like '*.sln' -or $_.Name -like '*.slnx' } | Select-Object -First 1
if (-not $solution) {
    Write-Error 'Run this script from the repository root.'
    exit 1
}

if ($Day -lt 1 -or $Day -gt 25) {
    Write-Error 'Day must be between 1 and 25.'
    exit 1
}

$name = 'Day{0:D2}' -f $Day
if (Test-Path $name) {
    Write-Error "$name already exists."
    exit 1
}

# Blank Program.cs stub written into every new day. Keep the header in sync with
# Day01/Program.cs; Part1/Part2 must stay unimplemented. Single-quoted so the
# backticks and quotes in the comments stay literal; {DAY}/{NAME} are filled in.
$programTemplate = @'
using AdventOfCode.Core;

// --- Day {DAY}: <title> ---
// https://adventofcode.com/2026/day/{DAY}
//
// Everything around the puzzles is handled for you:
//   - Runner reads input/puzzle.txt (or input/sample.txt with --sample)
//     and prints "Part 1: ..." / "Part 2: ...".
//   - `input` passed to your parts is the file contents with trailing
//     newlines trimmed; split/parse it however the puzzle needs.
//
// Usage:
//   dotnet run --project {NAME}              real input
//   dotnet run --project {NAME} -- --sample  example input
//   dotnet run --project {NAME} -- --bench   time the implementations
//
// To pit named alternative implementations against each other, wire
// Runner.Compare into Main - see AGENTS.md ("Comparing solutions").

namespace AdventOfCode.Year2026.{NAME};

internal static class Program
{
    public static void Main(string[] args) => Runner.Run(args, Part1, Part2);

    // TODO: read the puzzle at the URL above, then implement these two.
    public static long Part1(string input) => throw new NotImplementedException();

    public static long Part2(string input) => throw new NotImplementedException();
}
'@

New-Item -ItemType Directory -Path $name | Out-Null

# Project file: Day01's content with the day identifier fixed, renamed to DayXX.
$csprojPath = Join-Path $name ($name + '.csproj')
$csproj = (Get-Content 'Day01\Day01.csproj' -Raw) -replace 'Day01', $name
Set-Content -Path $csprojPath -Value $csproj -NoNewline

# Launch settings: Day01's content with the day identifier fixed.
New-Item -ItemType Directory -Path (Join-Path $name 'Properties') | Out-Null
$launch = (Get-Content 'Day01\Properties\launchSettings.json' -Raw) -replace 'Day01', $name
Set-Content -Path (Join-Path $name 'Properties\launchSettings.json') -Value $launch -NoNewline

# Blank Program.cs stub; Set-Content appends the single trailing newline.
$program = $programTemplate.Replace('{DAY}', [string]$Day).Replace('{NAME}', $name)
Set-Content -Path (Join-Path $name 'Program.cs') -Value $program.TrimEnd()

# Empty input folder; the prompt below writes sample.txt into it (AoCFetch creates it too).
New-Item -ItemType Directory -Path (Join-Path $name 'input') | Out-Null

dotnet sln add $csprojPath | Out-Null

Write-Host ''
Write-Host "Created $name."

# The example input lives in the puzzle description, so it can't be fetched.
# Ask for it now and write input/sample.txt; SKIP leaves that for later.
Write-Host ''
Write-Host "Puzzle: https://adventofcode.com/2026/day/$Day"
Write-Host 'The example input is part of the puzzle description, so it is not fetched automatically.'
Write-Host 'Paste or type the sample input below. Finish with a line containing only END (or SKIP to add it later).'
$sampleLines = [System.Collections.Generic.List[string]]::new()
$skipSample = $false
while ($true) {
    $line = Read-Host
    if ($null -eq $line) { break }
    if ($line -eq 'END') { break }
    if ($line -eq 'SKIP') { $skipSample = $true; break }
    $sampleLines.Add($line)
}
while ($sampleLines.Count -gt 0 -and $sampleLines[$sampleLines.Count - 1] -eq '') {
    $sampleLines.RemoveAt($sampleLines.Count - 1)
}

$samplePath = Join-Path $name 'input\sample.txt'
if (-not $skipSample -and $sampleLines.Count -gt 0) {
    Set-Content -Path $samplePath -Value (($sampleLines -join "`n") + "`n") -NoNewline
    Write-Host "Saved $($sampleLines.Count) line(s) of sample input to $samplePath."
} else {
    Write-Host "No sample saved - add the example input to $samplePath later."
}

Write-Host ''
Write-Host "  1. Fetch the real input: dotnet run --project tools/AoCFetch -- $Day"
Write-Host "  2. Put the puzzle title into $name\Program.cs"
Write-Host "  3. Solve:                dotnet run --project $name"
