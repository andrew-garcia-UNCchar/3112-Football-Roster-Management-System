namespace ITCS_3112_Project.Domain;

using System;
using System.Collections.Generic;
using System.Linq;

public class TrainingSession
{
    public Guid Id { get; }
    public DateTime ScheduledAt { get; private set; }
    public IReadOnlyList<Coach> Coaches { get; }
    public IReadOnlyList<Player> Players { get; }

    public TrainingSession(DateTime scheduledAt, IReadOnlyList<Coach> coaches, IReadOnlyList<Player> players)
    {
        ArgumentNullException.ThrowIfNull(coaches);
        ArgumentNullException.ThrowIfNull(players);

        List<Coach> selectedCoaches = new(coaches);
        List<Player> selectedPlayers = new(players);

        if (selectedCoaches.Count == 0 || selectedCoaches.Any(coach => coach.CoachId <= 0))
        {
            throw new ArgumentException(
                "At least one coach with a positive ID is required.",
                nameof(coaches));
        }

        if (selectedPlayers.Count == 0 || selectedPlayers.Any(player => player.StudentId <= 0))
        {
            throw new ArgumentException(
                "At least one player with a positive ID is required.",
                nameof(players));
        }

        if (selectedCoaches.Select(coach => coach.CoachId).Distinct().Count() != selectedCoaches.Count)
        {
            throw new ArgumentException(
                "A coach cannot be selected more than once.",
                nameof(coaches));
        }

        if (selectedPlayers.Select(player => player.StudentId).Distinct().Count() != selectedPlayers.Count)
        {
            throw new ArgumentException(
                "A player cannot be selected more than once.",
                nameof(players));
        }

        Id = Guid.NewGuid();
        Coaches = selectedCoaches.AsReadOnly();
        Players = selectedPlayers.AsReadOnly();

        Reschedule(scheduledAt);
    }

    public void Reschedule(DateTime newTime)
    {
        if (newTime.ToUniversalTime() <= DateTime.Now.ToUniversalTime())
        {
            throw new ArgumentOutOfRangeException(
                nameof(newTime),
                "The session must be scheduled in the future.");
        }

        foreach (Coach coach in Coaches)
        {
            if (!coach.IsAvailableAt(newTime))
            {
                throw new ArgumentException("The coach is not available.", nameof(coach));
            }
        }
            
        ScheduledAt =  newTime;
    }    
    
}