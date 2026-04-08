# GitLab Commit Analyzer

A .NET 10 console tool that fetches commits from **all your GitLab projects** over the last 18 months and analyzes daily commit frequency over time. Optionally, you can define a **boundary date** to split the data into two periods and compare them.

## What it does

1. Connects to your GitLab instance and retrieves all projects you have access to.
2. Fetches every commit in the last 18 months across all projects.
3. If a boundary date is provided, splits commits into **Before** and **After** periods.
4. Outputs to the console:
   - A **monthly table** with commit totals and period label.
   - An **ASCII bar chart** showing the monthly evolution.
   - A **summary** with average commits/day (and % change if a boundary is set).
5. Exports two **CSV files** ready for Excel or PowerBI:
   - `commits-aggregated.csv` — daily totals across all projects.
   - `commits-by-project.csv` — daily totals per project.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A GitLab **Personal Access Token** with `read_api` scope.

## Usage

```bash
dotnet run -- --url <gitlab-url> [--boundary <date>] [--token <token>]
```

### Parameters

| Parameter | Required | Description |
|-----------|----------|-------------|
| `--url` | ✅ Yes | GitLab base URL (e.g. `https://gitlab.mycompany.com`) |
| `--boundary` | ❌ No | Optional boundary date in `yyyy-MM-dd` format. When provided, commits are split into **Before** and **After** this date for comparison. |
| `--token` | ❌ No | GitLab Personal Access Token. If omitted, falls back to the `GITLAB_TOKEN` environment variable. |

### Token via environment variable

```bash
# Windows PowerShell
$env:GITLAB_TOKEN = "glpat-xxxxxxxxxxxx"

# Linux / macOS
export GITLAB_TOKEN="glpat-xxxxxxxxxxxx"
```

### Examples

```bash
# Show overall evolution with no period split
dotnet run -- --url https://gitlab.mycompany.com

# Split commits before/after a specific date
dotnet run -- --url https://gitlab.mycompany.com --boundary 2025-06-01

# With explicit token
dotnet run -- --url https://gitlab.mycompany.com --boundary 2025-06-01 --token glpat-xxxx

# Show help
dotnet run -- --help
```

## Output example

```
── Monthly Commit Chart ──────────────────────────────
2024-10 |██████████████████████                  | 1327
2024-11 |█████████████████████████               | 1501
...
2025-06 |█████████████████████████████████       | 1967 ◀
...
2026-03 |████████████████████████████████████████| 2371 ◀

  Cyan = Before boundary   Green = After boundary

── Summary ───────────────────────────────────────────
  Boundary date         : 2025-06-01
  Avg commits/day BEFORE: 77.32
  Avg commits/day AFTER : 75.12
  Change                : -2.8%

Exporting CSVs...
  📄 commits-aggregated.csv
  📄 commits-by-project.csv
```

## CSV format

### commits-aggregated.csv
| Date | Count | Period | Project |
|------|-------|--------|---------|
| 2025-05-10 | 42 | Before | ALL |

### commits-by-project.csv
| Date | Count | Period | Project |
|------|-------|--------|---------|
| 2025-05-10 | 5 | Before | MyApp |

> Both files can be opened directly in Excel or imported into PowerBI. Use the `Period` column to create a Before/After comparison chart, or ignore it for a plain time-series view.
