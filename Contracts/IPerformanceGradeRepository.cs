namespace ITCS_3112_Project.Contracts;

using Domain;

/// <summary>
/// Defines storage operations for each player's current performance grade.
/// </summary>
public interface IPerformanceGradeRepository
{
    /// <summary>
    /// Saves a player's current grade, replacing any previously stored grade for that player.
    /// </summary>
    /// <param name="studentId">The positive student ID associated with the grade.</param>
    /// <param name="grade">The non-null grade to save.</param>
    /// <remarks>
    /// Preconditions:
    /// - studentId must be positive.
    /// - grade must not be null.
    ///
    /// Postconditions:
    /// - The supplied grade is the one current grade stored for studentId.
    /// - Any previously stored grade for studentId is replaced; no history is kept.
    ///
    /// Expected failures:
    /// - ArgumentNullException when grade is null.
    /// - ArgumentException when studentId is not positive.
    ///
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="grade"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="studentId"/> is not positive.</exception>
    void Save(int studentId, PerformanceGrade grade);

    /// <summary>
    /// Finds the current grade stored for a student.
    /// </summary>
    /// <param name="studentId">The positive student ID to look up.</param>
    /// <returns>The stored grade, or null when no grade is stored for that student.</returns>
    /// <remarks>
    /// Preconditions:
    /// - studentId must be positive.
    ///
    /// Postconditions:
    /// - Returns the current stored grade or null when none exists.
    /// - Does not modify storage.
    ///
    /// Expected failures:
    /// - ArgumentException when studentId is not positive.
    ///
    /// Observable side effects:
    /// - None.
    /// </remarks>
    /// <exception cref="ArgumentException">Thrown when <paramref name="studentId"/> is not positive.</exception>
    PerformanceGrade? FindByStudentId(int studentId);
}
