namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

public class TrainingAvailabilityService : ITrainingAvailability
{
    private readonly IReadOnlyList<Coach> _coaches;

    public TrainingAvailabilityService(IReadOnlyList<Coach> coaches)
    {
        ArgumentNullException.ThrowIfNull(coaches);
        
        _coaches = coaches;
    }

    public IReadOnlyList<CoachAvailability> FindAvailableTimes(List<int> coachIds, DateTime date)
    {
        ArgumentNullException.ThrowIfNull(coachIds);

        if (coachIds.Count == 0 || coachIds.Any(id => id < 0) || coachIds.Distinct().Count() != coachIds.Count)
        {
            throw new ArgumentException("Select at least one coach using their ID.");
        }

        DateTime now = DateTime.Now;
        DateTime day = date.Date;
        
        if (day < now.Date)
        {
            throw new ArgumentException("The requested date cannot be in the past.");
        }

        List<Coach> selectedCoaches = new();

        foreach (int coachId in coachIds)
        {
            Coach? coach = _coaches.FirstOrDefault(item => item.CoachId == coachId);

            if (coach is null)
            {
                throw new ArgumentException($"No coach found with ID {coachId}.");
            }

            selectedCoaches.Add(coach);
        }

        DateTime searchStart = day == now.Date ? now : day;
        DateTime searchEnd = day.AddDays(1);

        List<CoachAvailability> commonTimes = new()
        {
            new CoachAvailability(searchStart, searchEnd)
        };

        foreach (Coach coach in selectedCoaches)
        {
            List<CoachAvailability> matches = new();

            foreach (CoachAvailability common in commonTimes)
            {
                foreach (CoachAvailability available in coach.Availability)
                {
                    DateTime start = common.Start > available.Start
                        ? common.Start
                        : available.Start;

                    DateTime end = common.End < available.End
                        ? common.End
                        : available.End;

                    if (start < end)
                    {
                        matches.Add(new CoachAvailability(start, end));
                    }
                }
            }

            commonTimes = matches;
        }

        return MergeAdjacentTimes(commonTimes);
    }

    private IReadOnlyList<CoachAvailability> MergeAdjacentTimes(List<CoachAvailability> times)
    {
        List<CoachAvailability> merged = new();

        foreach (CoachAvailability time in times.OrderBy(item => item.Start))
        {
            if (merged.Count > 0 && merged[^1].End == time.Start)
            {
                CoachAvailability previous = merged[^1];

                merged[^1] = new CoachAvailability(previous.Start, time.End);
            }
            else
            {
                merged.Add(time);
            }
        }

        return merged.AsReadOnly();
    }
}