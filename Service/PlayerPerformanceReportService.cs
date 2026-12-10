namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

/// <summary>
/// STRATEGY context. Coordinates the "view grade history and performance stats" use case.
/// It runs every injected <see cref="IGradeStatisticStrategy"/> over the player's history and
/// never knows which statistics exist, so new statistics need no change here.
/// </summary>
public sealed class PlayerPerformanceReportService : IPlayerPerformanceReportService
{
    private readonly IPlayerReader _playerReader;
    private readonly IPerformanceGradeHistoryReader _historyReader;
    private readonly IReadOnlyList<IGradeStatisticStrategy> _strategies;

    /// <param name="playerReader">Used to confirm the player exists.</param>
    /// <param name="historyReader">Used to retrieve the player's grade history.</param>
    /// <param name="strategies">The statistics to calculate; at least one, none null.</param>
    /// <exception cref="ArgumentNullException">Thrown when any argument or strategy is null.</exception>
    /// <exception cref="ArgumentException">Thrown when no strategies are supplied.</exception>
    public PlayerPerformanceReportService(
        IPlayerReader playerReader,
        IPerformanceGradeHistoryReader historyReader,
        IEnumerable<IGradeStatisticStrategy> strategies)
    {
        _playerReader = playerReader ?? throw new ArgumentNullException(nameof(playerReader));
        _historyReader = historyReader ?? throw new ArgumentNullException(nameof(historyReader));
        ArgumentNullException.ThrowIfNull(strategies);

        List<IGradeStatisticStrategy> copy = strategies.ToList();
        if (copy.Count == 0)
        {
            throw new ArgumentException("At least one statistic strategy is required.", nameof(strategies));
        }

        if (copy.Any(strategy => strategy is null))
        {
            throw new ArgumentNullException(nameof(strategies), "A strategy cannot be null.");
        }

        _strategies = copy.AsReadOnly();
    }

    /// <inheritdoc />
    public PlayerPerformanceReport GetReport(Coach requestingCoach, int studentId)
    {
        if (requestingCoach is null)
        {
            throw new UnauthorizedAccessException("Only a coach may view a player's performance history.");
        }

        if (studentId <= 0)
        {
            throw new ArgumentException("Student ID must be positive.", nameof(studentId));
        }

        Player player = _playerReader.GetPlayer(studentId);
        IReadOnlyList<GradeEntry> history = _historyReader.GetHistory(studentId);

        var statistics = new List<GradeStatistic>();
        if (history.Count > 0)
        {
            foreach (IGradeStatisticStrategy strategy in _strategies)
            {
                statistics.Add(new GradeStatistic(strategy.Name, strategy.Calculate(history)));
            }
        }

        return new PlayerPerformanceReport(player.StudentId, player.Name, history, statistics);
    }
}
