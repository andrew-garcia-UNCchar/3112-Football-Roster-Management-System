namespace ITCS_3112_Project.Contracts;

using System;
using System.Collections.Generic;
using Domain;

/// <summary>
/// Defines read-only access to every grade ever recorded for a player.
/// </summary>
public interface IPerformanceGradeHistoryReader
{
    /// <summary>
    /// Retrieves a player's recorded grades, oldest first.
    /// </summary>
    /// <param name="studentId">The positive student ID to look up.</param>
    /// <returns>A snapshot of the history; empty when the player has never been graded.</returns>
    /// <remarks>
    /// Postconditions:
    /// - Modifying the returned list never changes stored history.
    /// - Does not modify grades or history.
    /// </remarks>
    /// <exception cref="ArgumentException">Thrown when studentId is not positive.</exception>
    IReadOnlyList<GradeEntry> GetHistory(int studentId);
}
