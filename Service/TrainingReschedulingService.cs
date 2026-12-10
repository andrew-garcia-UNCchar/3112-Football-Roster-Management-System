using ITCS_3112_Project.Contracts;

namespace ITCS_3112_Project.Service;

using Domain;
using Contracts;

public class TrainingReschedulingService : ITrainingRescheduling
{
    private readonly ITrainingSessionRepository _sessions;
    
    public TrainingReschedulingService(ITrainingSessionRepository sessions)
    {
        _sessions = sessions;   
    }

    public TrainingSession RescheduleSession(Guid sessionId, int requestingCoachId, DateTime newTime)
    {
        if (sessionId.Equals(Guid.Empty))
        {
            throw new ArgumentException($"{nameof(sessionId)} cannot be empty.");
        }

        if (requestingCoachId <= 0)
        {
            throw new ArgumentException($"{nameof(requestingCoachId)} must be greater than zero.");
        }    
        
        TrainingSession session = _sessions.GetById(sessionId);

        if (!session.Coaches.Any(coach => coach.CoachId == requestingCoachId))
        {
            throw new ArgumentException("Only an assigned coach can reschedule this session.");
        }

        session.Reschedule(newTime);
        
        _sessions.Update(session);
        
        return session;
    }
}