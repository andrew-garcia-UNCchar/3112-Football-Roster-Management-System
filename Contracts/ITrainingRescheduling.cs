namespace ITCS_3112_Project.Contracts;

using Domain;

public interface ITrainingRescheduling
{
    TrainingSession RescheduleSession(
        Guid sessionID,
        int requestingCoachId,
        DateTime newTime);
}