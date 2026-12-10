namespace ITCS_3112_Project.Contracts;

using System;
using Domain;

/// <summary>
/// Defines the coach-facing workflow for viewing a position group's performance summary.
/// </summary>
public interface IPositionPerformanceSummaryService
{
    /// <summary>
    /// Summarizes the current grades and statuses of every player assigned to a position.
    /// </summary>
    /// <param name="requestingCoach">The coach making the request.</param>
    /// <param name="position">The position to summarize.</param>
    /// <returns>
    /// A summary. A position with no players returns a summary with a player count of zero.
    /// </returns>
    /// <remarks>
    /// Preconditions:
    /// - requestingCoach and position must not be null.
    ///
    /// Postconditions:
    /// - A player's current grade is their most recently recorded grade.
    /// - No player, grade or history is modified.
    /// </remarks>
    /// <exception cref="UnauthorizedAccessException">Thrown when requestingCoach is null.</exception>
    /// <exception cref="ArgumentNullException">Thrown when position is null.</exception>
    PositionPerformanceSummary GetSummary(Coach requestingCoach, Position position);
}
