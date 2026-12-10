namespace ITCS_3112_Project.Domain;

using System;
using System.Collections.Generic;

/// <summary>
/// Immutable performance summary for every player assigned to one position.
/// </summary>
public sealed class PositionPerformanceSummary
{
    public string PositionTitle { get; }

    /// <summary>Gets how many players are assigned to the position.</summary>
    public int PlayerCount { get; }

    /// <summary>Gets how many of those players have at least one grade.</summary>
    public int GradedCount { get; }

    /// <summary>Gets how many players have no grade yet.</summary>
    public int UngradedCount => PlayerCount - GradedCount;

    /// <summary>Gets the mean of the players' current grades, or null when nobody is graded.</summary>
    public double? AverageGrade { get; }

    /// <summary>Gets the highest current grade, or null when nobody is graded.</summary>
    public int? HighestGrade { get; }

    /// <summary>Gets the lowest current grade, or null when nobody is graded.</summary>
    public int? LowestGrade { get; }

    /// <summary>Gets how many players have each status. Every status appears, including those with zero.</summary>
    public IReadOnlyDictionary<PlayerStatus, int> StatusCounts { get; }

    public PositionPerformanceSummary(
        string positionTitle,
        int playerCount,
        int gradedCount,
        double? averageGrade,
        int? highestGrade,
        int? lowestGrade,
        IReadOnlyDictionary<PlayerStatus, int> statusCounts)
    {
        if (string.IsNullOrWhiteSpace(positionTitle))
        {
            throw new ArgumentException("Position title cannot be empty.", nameof(positionTitle));
        }

        if (playerCount < 0 || gradedCount < 0 || gradedCount > playerCount)
        {
            throw new ArgumentException("Counts must be non-negative and graded cannot exceed total.");
        }

        ArgumentNullException.ThrowIfNull(statusCounts);

        PositionTitle = positionTitle;
        PlayerCount = playerCount;
        GradedCount = gradedCount;
        AverageGrade = averageGrade;
        HighestGrade = highestGrade;
        LowestGrade = lowestGrade;
        StatusCounts = new Dictionary<PlayerStatus, int>(statusCounts);
    }
}
