namespace ITCS_3112_Project.Contracts;

using Domain;

public interface ITrainingSessionFacade
{
    TrainingSession ScheduleSession(List<int> coachIds, List<int> playerIds, DateTime scheduledAt);
    
    TrainingSession RescheduleSession(Guid sessionId, int requestingCoachId, DateTime newTime);
    
    CoachAvailability EstablishAvailability(int coachId, DateTime start,  DateTime end);
    
    IReadOnlyList<CoachAvailability> FindAvailableTimes(List<int> coachIds, DateTime date);
}