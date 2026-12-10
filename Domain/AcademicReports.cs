namespace ITCS_3112_Project.Domain;

using System;
using System.Collections.Generic;

public class EligibilityReportEntry
{
    public int StudentId { get; init; }
    public string PlayerName { get; init; } = string.Empty;
    public int CollegeYearsCompleted { get; init; }
    public bool IsRedshirt { get; init; }
    public int RemainingYears { get; init; }
    public EligibilityCategory Status { get; init; }
    public string Notes { get; init; } = string.Empty;
}

public class WeeklyAcademicProgressReport
{
    public DateTime GeneratedAt { get; init; } = DateTime.UtcNow;
    public int StudentId { get; init; }
    public string PlayerName { get; init; } = string.Empty;
    public double Gpa { get; init; }
    public int EnrolledCredits { get; init; }
    public AcademicRiskLevel RiskLevel { get; init; }
    public IReadOnlyList<string> ActiveFlags { get; init; } = Array.Empty<string>();
}