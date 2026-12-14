<#
.SYNOPSIS
    Creates a new day folder from the Day01 template and wires it into the solution.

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

Copy-Item 'Day01' $name -Recurse

# Rename the project file and fix up identifiers inside the copied files.
Rename-Item (Join-Path $name 'Day01.csproj') ($name + '.csproj')
Get-ChildItem $name -Recurse -File | ForEach-Object {
    $content = Get-Content $_.FullName -Raw
    $content = $content -replace 'Day01', $name
    $content = $content -replace 'Day 1: Dusty Shed', ('Day {0}: <title>' -f $Day)
    $content = $content -replace '2026/day/1\b', ('2026/day/{0}' -f $Day)
    Set-Content -Path $_.FullName -Value $content -NoNewline
}

# Start the new day without a stale puzzle input.
Remove-Item (Join-Path $name 'input\puzzle.txt') -ErrorAction SilentlyContinue

dotnet sln add (Join-Path $name ($name + '.csproj')) | Out-Null

Write-Host ''
Write-Host "Created $name."
Write-Host "  1. Fetch the input:  dotnet run --project tools/AoCFetch -- $Day"
Write-Host "  2. Put the puzzle title into $name\Program.cs"
Write-Host "  3. Solve:            dotnet run --project $name"
