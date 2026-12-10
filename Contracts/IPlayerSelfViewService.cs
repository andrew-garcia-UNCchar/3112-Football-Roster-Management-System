namespace ITCS_3112_Project.Contracts;

using ITCS_3112_Project.Auth;
using ITCS_3112_Project.Domain;

public interface IPlayerSelfViewService
{
    // Returns the requesting player's own summary.
    // Throws UnauthorizedAccessException if requestedStudentId is not the logged-in player.
    PlayerSelfViewDto GetMySummary(AuthenticatedPlayerDto requester, int requestedStudentId);
}
