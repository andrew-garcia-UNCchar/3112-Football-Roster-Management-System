namespace ITCS_3112_Project.Domain;

// One player's line in the roster report.
public sealed class RosterReportRow
{
    public int StudentId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? PositionTitle { get; init; }
    public string? CoachName { get; init; }
    public PlayerStatus Status { get; init; }
    public PerformanceGrade? Grade { get; init; }
    public bool IsEligible { get; init; }
    // Null when the academic advisor has not logged eligibility for this player yet.
    public EligibilityCategory? EligibilityCategory { get; init; }
    public int? RemainingEligibilityYears { get; init; }
    public int UpcomingSessionCount { get; init; }
}
