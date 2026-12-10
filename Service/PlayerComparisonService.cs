namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using Contracts;
using Domain;

/// <summary>
/// Coordinates the "compare two players for a starting spot" use case.
/// </summary>
public sealed class PlayerComparisonService : IPlayerComparisonService
{
    private const string NotEnoughData = "Not enough data";

    private readonly IPlayerReader _playerReader;
    private readonly IPerformanceGradeHistoryReader _historyReader;

    /// <exception cref="ArgumentNullException">Thrown when either dependency is null.</exception>
    public PlayerComparisonService(
        IPlayerReader playerReader,
        IPerformanceGradeHistoryReader historyReader)
    {
        _playerReader = playerReader ?? throw new ArgumentNullException(nameof(playerReader));
        _historyReader = historyReader ?? throw new ArgumentNullException(nameof(historyReader));
    }

    /// <inheritdoc />
    public PlayerComparison Compare(Coach requestingCoach, int firstStudentId, int secondStudentId)
    {
        if (requestingCoach is null)
        {
            throw new UnauthorizedAccessException("Only a coach may compare players.");
        }

        if (firstStudentId <= 0 || secondStudentId <= 0)
        {
            throw new ArgumentException("Student IDs must be positive.");
        }

        if (firstStudentId == secondStudentId)
        {
            throw new ArgumentException("Choose two different players to compare.");
        }

        Player first = _playerReader.GetPlayer(firstStudentId);
        Player second = _playerReader.GetPlayer(secondStudentId);

        Position? firstPosition = first.Position;
        Position? secondPosition = second.Position;
        if (firstPosition is null
            || secondPosition is null
            || !string.Equals(firstPosition.Title, secondPosition.Title, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Players must be assigned to the same position to be compared.");
        }

        (int? firstGrade, string firstTrend) = ReadGradeAndTrend(first.StudentId);
        (int? secondGrade, string secondTrend) = ReadGradeAndTrend(second.StudentId);

        return new PlayerComparison(
            firstPosition.Title,
            first.Name, firstGrade, firstTrend, first.Status,
            second.Name, secondGrade, secondTrend, second.Status,
            LeaderByGrade(first.Name, firstGrade, second.Name, secondGrade),
            LeaderByTrend(first.Name, firstTrend, second.Name, secondTrend),
            LeaderByAvailability(first, second));
    }

    // Trend compares the latest grade with the one before it.
    private (int? Grade, string Trend) ReadGradeAndTrend(int studentId)
    {
        IReadOnlyList<GradeEntry> history = _historyReader.GetHistory(studentId);

        if (history.Count == 0)
        {
            return (null, NotEnoughData);
        }

        int current = history[history.Count - 1].Grade.Score;
        if (history.Count == 1)
        {
            return (current, NotEnoughData);
        }

        int previous = history[history.Count - 2].Grade.Score;
        string trend = current > previous ? "Improving" : current < previous ? "Declining" : "Steady";
        return (current, trend);
    }

    private static string? LeaderByGrade(string firstName, int? firstGrade, string secondName, int? secondGrade)
    {
        if (firstGrade is null || secondGrade is null || firstGrade == secondGrade)
        {
            return null;
        }

        return firstGrade > secondGrade ? firstName : secondName;
    }

    private static string? LeaderByTrend(string firstName, string firstTrend, string secondName, string secondTrend)
    {
        int firstRank = TrendRank(firstTrend);
        int secondRank = TrendRank(secondTrend);

        if (firstRank < 0 || secondRank < 0 || firstRank == secondRank)
        {
            return null;
        }

        return firstRank > secondRank ? firstName : secondName;
    }

    private static string? LeaderByAvailability(Player first, Player second)
    {
        bool firstAvailable = first.Status == PlayerStatus.Healthy;
        bool secondAvailable = second.Status == PlayerStatus.Healthy;

        if (firstAvailable == secondAvailable)
        {
            return null;
        }

        return firstAvailable ? first.Name : second.Name;
    }

    private static int TrendRank(string trend)
    {
        return trend switch
        {
            "Improving" => 2,
            "Steady" => 1,
            "Declining" => 0,
            _ => -1
        };
    }
}
