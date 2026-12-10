namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

/// <summary>
/// Coordinates the "view a position-group performance summary" use case.
/// </summary>
public sealed class PositionPerformanceSummaryService : IPositionPerformanceSummaryService
{
    private readonly IPlayerReader _playerReader;
    private readonly IPerformanceGradeHistoryReader _historyReader;

    /// <exception cref="ArgumentNullException">Thrown when either dependency is null.</exception>
    public PositionPerformanceSummaryService(
        IPlayerReader playerReader,
        IPerformanceGradeHistoryReader historyReader)
    {
        _playerReader = playerReader ?? throw new ArgumentNullException(nameof(playerReader));
        _historyReader = historyReader ?? throw new ArgumentNullException(nameof(historyReader));
    }

    /// <inheritdoc />
    public PositionPerformanceSummary GetSummary(Coach requestingCoach, Position position)
    {
        if (requestingCoach is null)
        {
            throw new UnauthorizedAccessException("Only a coach may view a position's performance summary.");
        }

        ArgumentNullException.ThrowIfNull(position);

        List<Player> group = _playerReader.GetAllPlayers()
            .Where(player => player.Position is not null
                && string.Equals(player.Position.Title, position.Title, StringComparison.OrdinalIgnoreCase))
            .ToList();

        Dictionary<PlayerStatus, int> statusCounts = Enum.GetValues<PlayerStatus>()
            .ToDictionary(status => status, status => group.Count(player => player.Status == status));

        var currentScores = new List<int>();
        foreach (Player player in group)
        {
            IReadOnlyList<GradeEntry> history = _historyReader.GetHistory(player.StudentId);
            if (history.Count > 0)
            {
                currentScores.Add(history[history.Count - 1].Grade.Score);
            }
        }

        double? average = null;
        int? highest = null;
        int? lowest = null;
        if (currentScores.Count > 0)
        {
            average = Math.Round(currentScores.Average(), 1);
            highest = currentScores.Max();
            lowest = currentScores.Min();
        }

        return new PositionPerformanceSummary(
            position.Title,
            group.Count,
            currentScores.Count,
            average,
            highest,
            lowest,
            statusCounts);
    }
}
