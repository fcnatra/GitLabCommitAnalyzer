using System.CommandLine;
using GitLabCommitAnalyzer;

var boundaryOption = new Option<DateOnly?>("--boundary", "Optional boundary date (yyyy-MM-dd). When provided, commits are split into Before/After this date.");

var tokenOption = new Option<string?>("--token", "GitLab Personal Access Token. Falls back to GITLAB_TOKEN env var if not provided.");

var urlOption = new Option<string>("--url", "GitLab base URL (e.g. https://gitlab.mycompany.com)")
{
    IsRequired = true
};

var rootCommand = new RootCommand("GitLab Commit Analyzer — shows daily commit evolution over the last 18 months across all GitLab projects.")
{
    boundaryOption,
    tokenOption,
    urlOption
};

rootCommand.SetHandler(async (DateOnly? boundary, string? token, string url) =>
{
    var resolvedToken = token ?? Environment.GetEnvironmentVariable("GITLAB_TOKEN");
    if (string.IsNullOrWhiteSpace(resolvedToken))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Error.WriteLine("Error: GitLab token must be provided via --token or GITLAB_TOKEN environment variable.");
        Console.ResetColor();
        Environment.Exit(1);
    }

    await Orchestrator.RunAsync(url, resolvedToken!, boundary);

}, boundaryOption, tokenOption, urlOption);

return await rootCommand.InvokeAsync(args);
