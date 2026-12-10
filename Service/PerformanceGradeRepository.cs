namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using Contracts;
using Domain;

/// <summary>
/// In-memory implementation of the performance-grade repository. Stores each player's
/// current grade and, separately, every grade ever saved so coaches can view history.
/// </summary>
public sealed class PerformanceGradeRepository : IPerformanceGradeRepository, IPerformanceGradeHistoryReader
{
    private readonly Dictionary<int, PerformanceGrade> _grades = new();
    private readonly Dictionary<int, List<GradeEntry>> _history = new();
    private readonly Func<DateTime> _now;

    /// <param name="now">Optional time source so tests and demos can control timestamps.</param>
    public PerformanceGradeRepository(Func<DateTime>? now = null)
    {
        _now = now ?? (() => DateTime.Now);
    }

    /// <inheritdoc />
    public void Save(int studentId, PerformanceGrade grade)
    {
        ValidateStudentId(studentId);
        ArgumentNullException.ThrowIfNull(grade);

        _grades[studentId] = grade;

        if (!_history.TryGetValue(studentId, out List<GradeEntry>? entries))
        {
            entries = new List<GradeEntry>();
            _history[studentId] = entries;
        }

        entries.Add(new GradeEntry(grade, _now()));
    }

    /// <inheritdoc />
    public PerformanceGrade? FindByStudentId(int studentId)
    {
        ValidateStudentId(studentId);
        return _grades.GetValueOrDefault(studentId);
    }

    /// <inheritdoc />
    public IReadOnlyList<GradeEntry> GetHistory(int studentId)
    {
        ValidateStudentId(studentId);

        return _history.TryGetValue(studentId, out List<GradeEntry>? entries)
            ? new List<GradeEntry>(entries).AsReadOnly()
            : new List<GradeEntry>().AsReadOnly();
    }

    private static void ValidateStudentId(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException("Student ID must be positive.", nameof(studentId));
        }
    }
}