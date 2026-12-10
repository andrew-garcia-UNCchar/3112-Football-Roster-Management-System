namespace ITCS_3112_Project.Domain;

using System;
using System.Collections.Generic;

// A training session as shown to a player: when it is and which coaches run it.
// Deliberately leaves out the other players attending.
public sealed class UpcomingSessionDto
{
    public DateTime ScheduledAt { get; }
    public IReadOnlyList<string> CoachNames { get; }

    public UpcomingSessionDto(DateTime scheduledAt, IReadOnlyList<string> coachNames)
    {
        ScheduledAt = scheduledAt;
        CoachNames  = coachNames ?? throw new ArgumentNullException(nameof(coachNames));
    }
}
