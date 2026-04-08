using GitLabCommitAnalyzer;

namespace GitLabCommitAnalyzer.Tests;

public class CommitAggregatorTests
{
    private static readonly DateOnly Boundary = new(2025, 6, 1);

    [Fact]
    public void Aggregate_TagsCommitsBeforeBoundaryAsBefore()
    {
        var input = new Dictionary<string, List<DateOnly>>
        {
            ["ProjectA"] = [new DateOnly(2025, 5, 10), new DateOnly(2025, 5, 10)]
        };

        var result = CommitAggregator.Aggregate(input, Boundary);

        Assert.All(result, e => Assert.Equal("Before", e.Period));
    }

    [Fact]
    public void Aggregate_TagsCommitsOnOrAfterBoundaryAsAfter()
    {
        var input = new Dictionary<string, List<DateOnly>>
        {
            ["ProjectA"] = [new DateOnly(2025, 6, 1), new DateOnly(2025, 7, 15)]
        };

        var result = CommitAggregator.Aggregate(input, Boundary);

        Assert.All(result, e => Assert.Equal("After", e.Period));
    }

    [Fact]
    public void Aggregate_GroupsCommitsByDateAndProject()
    {
        var input = new Dictionary<string, List<DateOnly>>
        {
            ["ProjectA"] = [new DateOnly(2025, 5, 10), new DateOnly(2025, 5, 10), new DateOnly(2025, 5, 11)]
        };

        var result = CommitAggregator.Aggregate(input, Boundary);

        Assert.Equal(2, result.Count);
        Assert.Equal(2, result.First(e => e.Date == new DateOnly(2025, 5, 10)).Count);
        Assert.Equal(1, result.First(e => e.Date == new DateOnly(2025, 5, 11)).Count);
    }

    [Fact]
    public void ToAggregated_SumsCommitsAcrossProjectsPerDay()
    {
        var entries = new List<CommitEntry>
        {
            new(new DateOnly(2025, 5, 10), "ProjectA", 3, "Before"),
            new(new DateOnly(2025, 5, 10), "ProjectB", 2, "Before"),
            new(new DateOnly(2025, 5, 11), "ProjectA", 1, "Before"),
        };

        var result = CommitAggregator.ToAggregated(entries);

        Assert.Equal(2, result.Count);
        Assert.Equal(5, result.First(e => e.Date == new DateOnly(2025, 5, 10)).Count);
        Assert.Equal(1, result.First(e => e.Date == new DateOnly(2025, 5, 11)).Count);
    }

    [Fact]
    public void ToMonthly_GroupsByMonthAndAssignsPeriodCorrectly()
    {
        var entries = new List<CommitEntry>
        {
            new(new DateOnly(2025, 5, 10), "ALL", 3, "Before"),
            new(new DateOnly(2025, 5, 20), "ALL", 2, "Before"),
            new(new DateOnly(2025, 7, 5),  "ALL", 4, "After"),
        };

        var result = CommitAggregator.ToMonthly(entries, Boundary);

        Assert.Equal(2, result.Count);
        Assert.Equal(5, result.First(m => m.Month == 5).TotalCommits);
        Assert.Equal("Before", result.First(m => m.Month == 5).Period);
        Assert.Equal(4, result.First(m => m.Month == 7).TotalCommits);
        Assert.Equal("After", result.First(m => m.Month == 7).Period);
    }
}
