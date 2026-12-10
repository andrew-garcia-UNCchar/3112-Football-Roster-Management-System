namespace ITCS_3112_Project.Domain;

using System;
using System.Collections.Generic;

/// <summary>
/// Immutable snapshot of a player's grade history and calculated statistics for display to a coach.
/// </summary>
public sealed class PlayerPerformanceReport
{
    public int StudentId { get; }
    public string PlayerName { get; }

    /// <summary>Gets the grades ordered oldest to newest. Empty when the player has no grades.</summary>
    public IReadOnlyList<GradeEntry> History { get; }

    /// <summary>Gets one statistic per strategy. Empty when the player has no grades.</summary>
    public IReadOnlyList<GradeStatistic> Statistics { get; }

    public bool HasGrades => History.Count > 0;

    public PlayerPerformanceReport(
        int studentId,
        string playerName,
        IReadOnlyList<GradeEntry> history,
        IReadOnlyList<GradeStatistic> statistics)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException("Student ID must be positive.", nameof(studentId));
        }

        if (string.IsNullOrWhiteSpace(playerName))
        {
            throw new ArgumentException("Player name cannot be empty.", nameof(playerName));
        }

        ArgumentNullException.ThrowIfNull(history);
        ArgumentNullException.ThrowIfNull(statistics);

        StudentId = studentId;
        PlayerName = playerName;
        History = new List<GradeEntry>(history).AsReadOnly();
        Statistics = new List<GradeStatistic>(statistics).AsReadOnly();
    }
}
