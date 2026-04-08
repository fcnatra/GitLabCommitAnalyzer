using System.Net.Http.Headers;
using System.Text.Json;

namespace GitLabCommitAnalyzer;

public class GitLabClient(string baseUrl, string token)
{
    private readonly HttpClient _http = CreateHttpClient(baseUrl, token);

    private static HttpClient CreateHttpClient(string baseUrl, string token)
    {
        var client = new HttpClient { BaseAddress = new Uri(baseUrl.TrimEnd('/')) };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public async Task<List<GitLabProject>> GetAllProjectsAsync()
    {
        var projects = new List<GitLabProject>();
        var page = 1;

        while (true)
        {
            var url = $"/api/v4/projects?membership=true&per_page=100&page={page}";
            var batch = await GetPageAsync<GitLabProject>(url);
            if (batch.Count == 0) break;
            projects.AddRange(batch);
            page++;
        }

        return projects;
    }

    public async Task<List<GitLabCommit>> GetCommitsAsync(int projectId, DateOnly since, DateOnly until)
    {
        var commits = new List<GitLabCommit>();
        var page = 1;
        var sinceStr = since.ToString("yyyy-MM-dd");
        var untilStr = until.AddDays(1).ToString("yyyy-MM-dd");

        while (true)
        {
            var url = $"/api/v4/projects/{projectId}/repository/commits?all=true&since={sinceStr}&until={untilStr}&per_page=100&page={page}";
            var batch = await GetPageAsync<GitLabCommit>(url);
            if (batch.Count == 0) break;
            commits.AddRange(batch);
            page++;
        }

        return commits;
    }

    private async Task<List<T>> GetPageAsync<T>(string url)
    {
        var response = await _http.GetAsync(url);
        if (!response.IsSuccessStatusCode) return [];

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? [];
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };
}

public record GitLabProject(int Id, string Name);
public record GitLabCommit(string Id, string? CommittedDate);
