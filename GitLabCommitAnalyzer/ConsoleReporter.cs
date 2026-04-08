namespace GitLabCommitAnalyzer;

public static class ConsoleReporter
{
    public static void PrintTable(List<(int Year, int Month, int TotalCommits, string Period)> monthly)
    {
        Console.WriteLine();
        Console.WriteLine($"{"Month",-12} {"Commits",10} {"Period",10}");
        Console.WriteLine(new string('-', 36));

        foreach (var (year, month, total, period) in monthly)
        {
            var color = PeriodColor(period);
            Console.ForegroundColor = color;
            Console.WriteLine($"{year}-{month:D2}       {total,10}   {period,10}");
            Console.ResetColor();
        }
    }

    public static void PrintBarChart(List<(int Year, int Month, int TotalCommits, string Period)> monthly)
    {
        Console.WriteLine();
        Console.WriteLine("── Monthly Commit Chart ──────────────────────────────");

        var max = monthly.Max(m => m.TotalCommits);
        const int barWidth = 40;

        foreach (var (year, month, total, period) in monthly)
        {
            var filled = max == 0 ? 0 : (int)Math.Round((double)total / max * barWidth);
            var bar = new string('█', filled).PadRight(barWidth);
            var label = $"{year}-{month:D2}";
            var marker = period == "After" ? " ◀" : "";

            Console.ForegroundColor = PeriodColor(period);
            Console.WriteLine($"{label} |{bar}| {total,4}{marker}");
            Console.ResetColor();
        }

        Console.WriteLine();
        if (monthly.Any(m => m.Period != "All"))
            Console.WriteLine("  Cyan = Before boundary   Green = After boundary");
    }

    public static void PrintSummary(List<CommitEntry> aggregated, DateOnly? boundary)
    {
        Console.WriteLine();
        Console.WriteLine("── Summary ───────────────────────────────────────────");

        if (boundary is null)
        {
            var days = aggregated.Select(e => e.Date).Distinct().Count();
            var avg = days == 0 ? 0 : aggregated.Sum(e => e.Count) / (double)days;
            Console.WriteLine($"  Total commits       : {aggregated.Sum(e => e.Count)}");
            Console.WriteLine($"  Avg commits/day     : {avg:F2}");
        }
        else
        {
            var before = aggregated.Where(e => e.Period == "Before").ToList();
            var after  = aggregated.Where(e => e.Period == "After").ToList();

            var avgBefore = before.Count == 0 ? 0 : before.Sum(e => e.Count) / (double)before.Select(e => e.Date).Distinct().Count();
            var avgAfter  = after.Count  == 0 ? 0 : after.Sum(e => e.Count)  / (double)after.Select(e => e.Date).Distinct().Count();
            var change    = avgBefore == 0 ? 0 : (avgAfter - avgBefore) / avgBefore * 100;

            Console.WriteLine($"  Boundary date         : {boundary}");
            Console.WriteLine($"  Avg commits/day BEFORE: {avgBefore:F2}");
            Console.WriteLine($"  Avg commits/day AFTER : {avgAfter:F2}");

            Console.ForegroundColor = change >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"  Change                : {change:+0.0;-0.0}%");
            Console.ResetColor();
        }

        Console.WriteLine();
    }

    private static ConsoleColor PeriodColor(string period) => period switch
    {
        "Before" => ConsoleColor.Cyan,
        "After"  => ConsoleColor.Green,
        _        => ConsoleColor.White
    };
}
