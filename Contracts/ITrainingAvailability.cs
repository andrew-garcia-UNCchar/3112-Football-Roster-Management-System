namespace ITCS_3112_Project.Contracts;

using Domain;

public interface ITrainingAvailability
{
    IReadOnlyList<CoachAvailability> FindAvailableTimes(List<int> coachIds, DateTime date);
}