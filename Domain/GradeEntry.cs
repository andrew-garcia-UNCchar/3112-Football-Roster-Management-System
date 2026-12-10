namespace ITCS_3112_Project.Domain;

using System;

/// <summary>
/// Represents one performance grade recorded for a player at a point in time.
/// </summary>
public sealed class GradeEntry
{
    /// <summary>Gets the grade that was assigned.</summary>
    public PerformanceGrade Grade { get; }

    /// <summary>Gets when the grade was assigned.</summary>
    public DateTime RecordedAt { get; }

    /// <exception cref="ArgumentNullException">Thrown when <paramref name="grade"/> is null.</exception>
    public GradeEntry(PerformanceGrade grade, DateTime recordedAt)
    {
        Grade = grade ?? throw new ArgumentNullException(nameof(grade));
        RecordedAt = recordedAt;
    }
}
