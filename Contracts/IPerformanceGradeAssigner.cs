namespace ITCS_3112_Project.Contracts;

using Domain;

/// <summary>
/// Defines the contract for assigning or replacing a player's current performance grade.
/// </summary>
public interface IPerformanceGradeAssigner
{
    /// <summary>
    /// Assigns a grade to an existing player, replacing any previously assigned grade.
    /// </summary>
    /// <param name="studentId">The positive student ID of an existing player.</param>
    /// <param name="grade">The non-null performance grade to assign.</param>
    /// <remarks>
    /// Preconditions:
    /// - studentId must be positive and identify an existing player.
    /// - grade must not be null and must represent a score from 0 through 100.
    ///
    /// Postconditions:
    /// - The player's current grade is the supplied grade.
    /// - Any previous grade for this player is replaced; grade history is not retained.
    /// - Other players' grades are unchanged.
    ///
    /// Expected failures:
    /// - ArgumentNullException when grade is null.
    /// - ArgumentException when studentId is not positive or no player has that ID.
    ///
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="grade"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="studentId"/> is not positive or the player does not exist.
    /// </exception>
    void AssignGrade(int studentId, PerformanceGrade grade);
}
