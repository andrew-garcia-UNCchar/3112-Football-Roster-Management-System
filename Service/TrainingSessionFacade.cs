namespace ITCS_3112_Project.Service;

using Contracts;
using Domain;

public class TrainingSessionFacade : ITrainingSessionFacade
{
    private readonly ITrainingScheduling _scheduling;
    private readonly ITrainingRescheduling  _rescheduling;
    private readonly ICoachAvailability _coachAvailability;
    private readonly ITrainingAvailability _trainingAvailability;

    public TrainingSessionFacade(ITrainingScheduling scheduling, ITrainingRescheduling rescheduling, ICoachAvailability coachAvailability, ITrainingAvailability trainingAvailability)
    {
        _scheduling = scheduling;
        _rescheduling = rescheduling;
        _coachAvailability = coachAvailability;
        _trainingAvailability = trainingAvailability;
    }

    public TrainingSession ScheduleSession(List<int> coachIds, List<int> playerIds, DateTime scheduledAt)
    {
        return _scheduling.ScheduleSession(coachIds, playerIds, scheduledAt);
    }

    public TrainingSession RescheduleSession(Guid sessionId, int requestingCoachId, DateTime newTime)
    {
        return _rescheduling.RescheduleSession(sessionId, requestingCoachId, newTime);
    }

    public CoachAvailability EstablishAvailability(int coachId, DateTime start, DateTime end)
    {
        return _coachAvailability.EstablishAvailability(coachId, start, end);
    }

    public IReadOnlyList<CoachAvailability> FindAvailableTimes(List<int> coachIds, DateTime date)
    {
        return _trainingAvailability.FindAvailableTimes(coachIds, date);
    }
}