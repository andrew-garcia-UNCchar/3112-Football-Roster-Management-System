namespace ITCS_3112_Project.Contracts;

using System;
using Domain;

/// <summary>
/// Defines the coach-facing workflow for comparing two players at the same position.
/// </summary>
public interface IPlayerComparisonService
{
    /// <summary>
    /// Compares two players' current grade, grade trend (latest vs previous grade) and availability.
    /// </summary>
    /// <param name="requestingCoach">The coach making the request.</param>
    /// <param name="firstStudentId">The positive student ID of the first player.</param>
    /// <param name="secondStudentId">The positive student ID of the second player.</param>
    /// <returns>A comparison showing each player's values and who leads in each area.</returns>
    /// <remarks>
    /// Preconditions:
    /// - requestingCoach must not be null.
    /// - Both IDs must be positive, different, and identify existing players.
    /// - Both players must be assigned to the same position.
    ///
    /// Postconditions:
    /// - When any precondition fails, nothing is returned.
    /// - No player, grade or history is modified.
    /// </remarks>
    /// <exception cref="UnauthorizedAccessException">Thrown when requestingCoach is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when an ID is not positive, both IDs are the same, a player does not exist,
    /// or the players do not share a position.
    /// </exception>
    PlayerComparison Compare(Coach requestingCoach, int firstStudentId, int secondStudentId);
}
