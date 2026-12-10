namespace ITCS_3112_Project.Domain;

using System;
using System.Collections.Generic;

// Everything a logged-in player is allowed to see about themselves.
public sealed class PlayerSelfViewDto
{
    public int StudentId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? PositionTitle { get; init; }
    public string? CoachName { get; init; }
    public int? JerseyNumber { get; init; }
    public PlayerStatus Status { get; init; }

    public PerformanceGrade? Grade { get; init; }
    public string GradeText => Grade is null ? "Not graded" : $"{Grade.Score} ({Grade.Letter})";

    public bool IsEligible { get; init; }
    // Null when the academic advisor has not logged eligibility for this player yet.
    public EligibilityCategory? EligibilityCategory { get; init; }
    public int? RemainingEligibilityYears { get; init; }

    // Null when no academic standing has been logged yet.
    public AcademicRiskLevel? AcademicRiskLevel { get; init; }
    public IReadOnlyList<string> AcademicFlags { get; init; } = Array.Empty<string>();

    public IReadOnlyList<UpcomingSessionDto> UpcomingSessions { get; init; } = Array.Empty<UpcomingSessionDto>();
}
