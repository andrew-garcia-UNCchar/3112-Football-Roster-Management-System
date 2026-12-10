namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;

// Writes a RosterReport as a CSV file named roster_<date>_<time>.csv.
public sealed class CsvRosterReportExporter : IRosterReportExporter
{
    private static readonly string[] Header =
    {
        "StudentId", "Name", "Position", "Coach", "Status",
        "GradeScore", "GradeLetter", "Eligible", "EligibilityCategory",
        "RemainingYears", "UpcomingSessions"
    };

    public string Export(RosterReport report, string outputDirectory)
    {
        ArgumentNullException.ThrowIfNull(report);

        if (string.IsNullOrWhiteSpace(outputDirectory))
        {
            throw new ArgumentException("Output directory cannot be empty.", nameof(outputDirectory));
        }

        string directory = Path.GetFullPath(outputDirectory);
        Directory.CreateDirectory(directory);

        string fileName = $"roster_{report.GeneratedAt:yyyy-MM-dd_HHmmss}.csv";
        string filePath = Path.Combine(directory, fileName);

        StringBuilder csv = new();
        csv.AppendLine(string.Join(",", Header));

        foreach (RosterReportRow row in report.Rows)
        {
            csv.AppendLine(ToCsvLine(new[]
            {
                row.StudentId.ToString(),
                row.Name,
                row.PositionTitle ?? "Unassigned",
                row.CoachName ?? "Unassigned",
                row.Status.ToString(),
                row.Grade?.Score.ToString() ?? "",
                row.Grade?.Letter ?? "Not graded",
                row.IsEligible ? "Yes" : "No",
                row.EligibilityCategory?.ToString() ?? "Not recorded",
                row.RemainingEligibilityYears?.ToString() ?? "",
                row.UpcomingSessionCount.ToString()
            }));
        }

        File.WriteAllText(filePath, csv.ToString());
        return filePath;
    }

    private static string ToCsvLine(IEnumerable<string> values)
    {
        List<string> escaped = new();

        foreach (string value in values)
        {
            escaped.Add(Escape(value));
        }

        return string.Join(",", escaped);
    }

    // Quotes a value if it contains a comma, quote or line break, doubling any inner quotes.
    private static string Escape(string value)
    {
        if (value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0)
        {
            return value;
        }

        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
