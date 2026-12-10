namespace ITCS_3112_Project.Contracts;

using System;
using System.Collections.Generic;
using Domain;

/// <summary>
/// STRATEGY (Gang of Four, behavioral). Defines one interchangeable way to calculate a
/// single statistic from a player's grade history. New statistics are added by writing a
/// new implementation; the report service does not change.
/// </summary>
public interface IGradeStatisticStrategy
{
    /// <summary>Gets the label shown with the calculated value, such as "Average".</summary>
    string Name { get; }

    /// <summary>
    /// Calculates the statistic from a grade history.
    /// </summary>
    /// <param name="history">Grades ordered oldest to newest; must contain at least one entry.</param>
    /// <returns>The calculated value.</returns>
    /// <remarks>
    /// Preconditions:
    /// - history is not null and contains at least one entry.
    ///
    /// Postconditions:
    /// - history is not modified.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when history is null.</exception>
    /// <exception cref="ArgumentException">Thrown when history is empty.</exception>
    double Calculate(IReadOnlyList<GradeEntry> history);
}
