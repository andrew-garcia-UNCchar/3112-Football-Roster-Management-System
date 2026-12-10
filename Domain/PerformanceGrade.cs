namespace ITCS_3112_Project.Domain;

using System;

/// <summary>
/// Represents an immutable performance grade calculated from a score.
/// </summary>
public sealed class PerformanceGrade
{
    /// <summary>
    /// Gets the numeric score used to calculate the grade.
    /// </summary>
    public int Score { get; }

    /// <summary>
    /// Gets the letter grade derived from <see cref="Score"/>.
    /// </summary>
    public string Letter => Score switch
    {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= 60 => "D",
        _ => "F"
    };

    /// <summary>
    /// Creates a performance grade for a score from 0 through 100.
    /// </summary>
    /// <param name="score">The numeric score, inclusive from 0 to 100.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="score"/> is less than 0 or greater than 100.
    /// </exception>
    public PerformanceGrade(int score)
    {
        if (score < 0 || score > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(score), score, "Score must be between 0 and 100, inclusive.");
        }

        Score = score;
    }
}
