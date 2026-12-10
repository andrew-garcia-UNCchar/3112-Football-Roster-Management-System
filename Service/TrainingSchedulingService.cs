namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

public class TrainingSchedulingService : ITrainingScheduling
{
    private readonly IPlayerService _players;
    private readonly ITrainingSessionRepository _sessions;
    private readonly IReadOnlyList<Coach> _coaches;

    public TrainingSchedulingService(IPlayerService playerService, ITrainingSessionRepository sessionRepository, IReadOnlyList<Coach> coaches)
    {
        ArgumentNullException.ThrowIfNull(playerService);
        ArgumentNullException.ThrowIfNull(sessionRepository);
        ArgumentNullException.ThrowIfNull(coaches);

        List<Coach> availableCoaches = new(coaches);

        if (availableCoaches.Any(coach => coach.CoachId <= 0) ||
            availableCoaches.Select(coach => coach.CoachId).Distinct().Count()
            != availableCoaches.Count)
        {
            throw new ArgumentException(
                "Available coaches must have distinct positive IDs.",
                nameof(coaches));
        }

        _players = playerService;
        _sessions = sessionRepository;
        _coaches = availableCoaches.AsReadOnly();
    }

    /// <inheritdoc />
    public TrainingSession ScheduleSession(List<int> coachIds, List<int> playerIds, DateTime scheduledAt)
    {
        ArgumentNullException.ThrowIfNull(coachIds);
        ArgumentNullException.ThrowIfNull(playerIds);

        List<int> selectedCoachIds = new(coachIds);
        List<int> selectedPlayerIds = new(playerIds);

        if (selectedCoachIds.Count == 0 ||
            selectedCoachIds.Any(id => id <= 0) ||
            selectedCoachIds.Distinct().Count() != selectedCoachIds.Count)
        {
            throw new ArgumentException(
                "Select at least one coach using distinct positive IDs.",
                nameof(coachIds));
        }

        if (selectedPlayerIds.Count == 0 ||
            selectedPlayerIds.Any(id => id <= 0) ||
            selectedPlayerIds.Distinct().Count() != selectedPlayerIds.Count)
        {
            throw new ArgumentException(
                "Select at least one player using distinct positive IDs.",
                nameof(playerIds));
        }

        List<Player> selectedPlayers = new();

        foreach (int playerId in selectedPlayerIds)
        {
            selectedPlayers.Add(_players.GetPlayer(playerId));
        }

        List<Coach> selectedCoaches = new();

        foreach (int coachId in selectedCoachIds)
        {
            Coach? coach = _coaches.FirstOrDefault(item => item.CoachId == coachId);

            if (coach is null)
            {
                throw new ArgumentException(
                    $"No coach found with ID {coachId}.",
                    nameof(coachIds));
            }

            selectedCoaches.Add(coach);
        }

        TrainingSession session = new(scheduledAt, selectedCoaches, selectedPlayers);

        _sessions.Add(session);

        return session;
    }
}