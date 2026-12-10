namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using Contracts;
using Domain;

/// <summary>
/// Builds player dashboards by combining player information with each player's current grade.
/// </summary>
public sealed class PlayerDashboardService : IPlayerDashboardService
{
    private readonly IPlayerReader _playerReader;
    private readonly IPerformanceGradeReader _gradeReader;

    /// <summary>
    /// Creates a service using abstractions for player lookup and grade retrieval.
    /// </summary>
    /// <param name="playerReader">Used to retrieve the players to show.</param>
    /// <param name="gradeReader">Used to retrieve each player's current grade.</param>
    /// <exception cref="ArgumentNullException">Thrown when either dependency is null.</exception>
    public PlayerDashboardService(
        IPlayerReader playerReader,
        IPerformanceGradeReader gradeReader)
    {
        _playerReader = playerReader ?? throw new ArgumentNullException(nameof(playerReader));
        _gradeReader = gradeReader ?? throw new ArgumentNullException(nameof(gradeReader));
    }

    /// <inheritdoc />
    public IReadOnlyList<PlayerDashboard> GetAllDashboards()
    {
        List<PlayerDashboard> dashboards = new();

        foreach (Player player in _playerReader.GetAllPlayers())
        {
            PerformanceGrade? grade = _gradeReader.GetGrade(player.StudentId);

            dashboards.Add(new PlayerDashboard(
                player.StudentId,
                player.Name,
                player.UniversityEmail,
                player.PhoneNumber,
                player.EligibilityStatus,
                player.Position?.Title,
                player.Coach?.Name,
                player.Status,
                grade));
        }

        return dashboards.AsReadOnly();
    }
}
