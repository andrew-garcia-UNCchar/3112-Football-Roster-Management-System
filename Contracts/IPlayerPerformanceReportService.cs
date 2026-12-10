namespace ITCS_3112_Project.Contracts;

using System;
using Domain;

/// <summary>
/// Defines the coach-facing workflow for viewing a player's grade history and statistics.
/// </summary>
public interface IPlayerPerformanceReportService
{
    /// <summary>
    /// Builds the performance report for an existing player.
    /// </summary>
    /// <param name="requestingCoach">The coach making the request.</param>
    /// <param name="studentId">The positive student ID of an existing player.</param>
    /// <returns>A report; its Statistics is null when the player has no grades.</returns>
    /// <remarks>
    /// Preconditions:
    /// - requestingCoach must not be null.
    /// - studentId must be positive and identify an existing player.
    ///
    /// Postconditions:
    /// - No player, grade or history is modified.
    /// </remarks>
    /// <exception cref="UnauthorizedAccessException">Thrown when requestingCoach is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when studentId is not positive or no player has that ID.
    /// </exception>
    PlayerPerformanceReport GetReport(Coach requestingCoach, int studentId);
}
