namespace GitLabCommitAnalyzer;

public static class Orchestrator
{
    public static async Task RunAsync(string gitLabUrl, string token, DateOnly? boundary)
    {
        var since = DateOnly.FromDateTime(DateTime.Today.AddMonths(-18));
        var until = DateOnly.FromDateTime(DateTime.Today);

        Console.WriteLine($"Fetching commits from {since} to {until} (boundary: {boundary})...");

        var client = new GitLabClient(gitLabUrl, token);
        var projects = await client.GetAllProjectsAsync();

        Console.WriteLine($"Found {projects.Count} project(s). Fetching commits...");

        var commitsByProject = new Dictionary<string, List<DateOnly>>();

        foreach (var project in projects)
        {
            Console.Write($"  ↳ {project.Name}...");
            var commits = await client.GetCommitsAsync(project.Id, since, until);
            var dates = commits
                .Where(c => c.CommittedDate is not null)
                .Select(c => DateOnly.Parse(c.CommittedDate![..10]))
                .ToList();
            commitsByProject[project.Name] = dates;
            Console.WriteLine($" {dates.Count} commits");
        }

        var byProject  = CommitAggregator.Aggregate(commitsByProject, boundary);
        var aggregated = CommitAggregator.ToAggregated(byProject);
        var monthly    = CommitAggregator.ToMonthly(aggregated, boundary);

        ConsoleReporter.PrintTable(monthly);
        ConsoleReporter.PrintBarChart(monthly);
        ConsoleReporter.PrintSummary(aggregated, boundary);

        Console.WriteLine("Exporting CSVs...");
        CsvExporter.Export(aggregated, byProject);
    }
}
