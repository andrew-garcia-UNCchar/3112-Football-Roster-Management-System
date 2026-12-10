namespace ITCS_3112_Project.Contracts;

using Domain;

/// <summary>
/// Defines read-only access to a player's current performance grade.
/// </summary>
public interface IPerformanceGradeReader
{
    /// <summary>
    /// Retrieves the current grade for an existing player, if one has been assigned.
    /// </summary>
    /// <param name="studentId">The positive student ID of an existing player.</param>
    /// <returns>The player's current grade, or null when the player has not been graded.</returns>
    /// <remarks>
    /// Preconditions:
    /// - studentId must be positive and identify an existing player.
    ///
    /// Postconditions:
    /// - Returns the player's current grade, or null if no grade has been assigned.
    /// - Does not modify grades or player information.
    ///
    /// Expected failures:
    /// - ArgumentException when studentId is not positive or no player has that ID.
    ///
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="studentId"/> is not positive or the player does not exist.
    /// </exception>
    PerformanceGrade? GetGrade(int studentId);
}
