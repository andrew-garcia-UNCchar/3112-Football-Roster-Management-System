namespace ITCS_3112_Project.Domain;

/// <summary>
/// Immutable side-by-side comparison of two players at the same position.
/// A leader is null when there is no clear leader (a tie or missing data).
/// </summary>
public sealed record PlayerComparison(
    string PositionTitle,
    string FirstName,
    int? FirstGrade,
    string FirstTrend,
    PlayerStatus FirstStatus,
    string SecondName,
    int? SecondGrade,
    string SecondTrend,
    PlayerStatus SecondStatus,
    string? GradeLeader,
    string? TrendLeader,
    string? AvailabilityLeader);
