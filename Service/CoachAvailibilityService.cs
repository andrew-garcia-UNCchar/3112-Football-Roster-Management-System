namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

public class CoachAvailibilityService : ICoachAvailability
{
    private readonly IReadOnlyList<Coach> _coaches;

    public CoachAvailibilityService(IReadOnlyList<Coach> coaches)
    {
        ArgumentNullException.ThrowIfNull(coaches);
        _coaches = coaches;
    }

    public CoachAvailability EstablishAvailability(
        int coachId,
        DateTime start,
        DateTime end)
    {
        if (coachId <= 0)
        {
            throw new ArgumentException("Coach ID must be greater than 0");
        }

        Coach? coach = _coaches.FirstOrDefault(item => item.CoachId == coachId);

        if (coach is null)
        {
            throw new ArgumentException("No coach was found.");
        }

        CoachAvailability availability = new(start, end);
        
        coach.AddAvailability(availability);
        
        return availability;
    }
}