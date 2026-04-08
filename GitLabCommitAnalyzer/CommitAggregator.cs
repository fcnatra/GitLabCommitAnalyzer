namespace GitLabCommitAnalyzer;

public record CommitEntry(DateOnly Date, string Project, int Count, string Period);

public class CommitAggregator
{
    public static List<CommitEntry> Aggregate(
        Dictionary<string, List<DateOnly>> commitsByProject,
        DateOnly? boundary)
    {
        return commitsByProject
            .SelectMany(kv => kv.Value
                .GroupBy(d => d)
                .Select(g => new CommitEntry(
                    g.Key,
                    kv.Key,
                    g.Count(),
                    ResolvePeriod(g.Key, boundary))))
            .OrderBy(e => e.Date)
            .ToList();
    }

    public static List<CommitEntry> ToAggregated(List<CommitEntry> entries)
    {
        return entries
            .GroupBy(e => e.Date)
            .Select(g => new CommitEntry(
                g.Key,
                "ALL",
                g.Sum(e => e.Count),
                g.First().Period))
            .OrderBy(e => e.Date)
            .ToList();
    }

    public static List<(int Year, int Month, int TotalCommits, string Period)> ToMonthly(
        List<CommitEntry> aggregated, DateOnly? boundary)
    {
        return aggregated
            .GroupBy(e => (e.Date.Year, e.Date.Month))
            .Select(g =>
            {
                var firstDay = new DateOnly(g.Key.Year, g.Key.Month, 1);
                return (g.Key.Year, g.Key.Month, g.Sum(e => e.Count), ResolvePeriod(firstDay, boundary));
            })
            .OrderBy(m => m.Year).ThenBy(m => m.Month)
            .ToList();
    }

    private static string ResolvePeriod(DateOnly date, DateOnly? boundary) =>
        boundary is null ? "All" : date < boundary ? "Before" : "After";
}
