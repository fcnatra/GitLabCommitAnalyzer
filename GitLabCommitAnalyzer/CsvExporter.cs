using CsvHelper;
using System.Globalization;

namespace GitLabCommitAnalyzer;

public static class CsvExporter
{
    public static void Export(List<CommitEntry> aggregated, List<CommitEntry> byProject)
    {
        WriteFile("commits-aggregated.csv", aggregated);
        WriteFile("commits-by-project.csv", byProject);

        Console.WriteLine($"  📄 commits-aggregated.csv");
        Console.WriteLine($"  📄 commits-by-project.csv");
    }

    private static void WriteFile(string fileName, List<CommitEntry> entries)
    {
        using var writer = new StreamWriter(fileName);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
        csv.WriteRecords(entries);
    }
}
