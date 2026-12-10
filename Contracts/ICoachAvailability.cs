namespace ITCS_3112_Project.Contracts;

using Domain; 

public interface ICoachAvailability
{
    CoachAvailability EstablishAvailability(
        int coachId,
        DateTime start,
        DateTime end);
    
}