namespace ITCS_3112_Project.Service;

using System;
using Contracts;
using Domain;

/// <summary>
/// Coordinates grade assignment and retrieval for existing players.
/// </summary>
public sealed class PerformanceGradeService : IPerformanceGradeAssigner, IPerformanceGradeReader
{
    private readonly IPlayerService _playerService;
    private readonly IPerformanceGradeRepository _gradeRepository;

    /// <summary>
    /// Creates a service using abstractions for player lookup and grade storage.
    /// </summary>
    /// <param name="playerService">Service used to verify that players exist.</param>
    /// <param name="gradeRepository">Repository used to save and retrieve current grades.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when either dependency is null.
    /// </exception>
    public PerformanceGradeService(
        IPlayerService playerService,
        IPerformanceGradeRepository gradeRepository)
    {
        _playerService = playerService ?? throw new ArgumentNullException(nameof(playerService));
        _gradeRepository = gradeRepository ?? throw new ArgumentNullException(nameof(gradeRepository));
    }

    /// <inheritdoc />
    public void AssignGrade(int studentId, PerformanceGrade grade)
    {
        ValidateStudentId(studentId);
        ArgumentNullException.ThrowIfNull(grade);

        _playerService.GetPlayer(studentId);
        _gradeRepository.Save(studentId, grade);
    }

    /// <inheritdoc />
    public PerformanceGrade? GetGrade(int studentId)
    {
        ValidateStudentId(studentId);

        _playerService.GetPlayer(studentId);
        return _gradeRepository.FindByStudentId(studentId);
    }

    private static void ValidateStudentId(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException("Student ID must be positive.", nameof(studentId));
        }
    }
}
