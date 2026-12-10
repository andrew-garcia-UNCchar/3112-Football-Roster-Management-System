namespace ITCS_3112_Project.Contracts;

using Domain;

/// <summary>
/// Provides dashboard information for players.
/// </summary>
public interface IPlayerDashboardService
{
    /// <summary>
    /// Builds a dashboard for every player currently managed by the system.
    /// </summary>
    /// <returns>
    /// A non-null, read-only list containing one <see cref="PlayerDashboard"/> per managed
    /// player, in the same order as <see cref="IPlayerReader.GetAllPlayers"/>. The list is
    /// empty when no players are managed.
    /// </returns>
    /// <remarks>
    /// Preconditions:
    /// - None for the caller. Every managed player must have a positive student ID.
    ///
    /// Postconditions:
    /// - Each dashboard shows the player's student ID, name, university email, phone number,
    ///   eligibility, position title, coach name, status, and current grade as of the call.
    /// - A player who has not been graded has a null Grade, and GradeText is "Not graded".
    /// - Each dashboard is an immutable snapshot; later changes to a player or grade do not
    ///   alter dashboards already returned.
    /// - Player information and grades are unchanged.
    ///
    /// Expected failures:
    /// - ArgumentException when a collaborator rejects a managed player, for example when
    ///   a managed player has a non-positive student ID or is removed while the dashboards
    ///   are being built. No partial list is returned.
    ///
    /// Observable side effects:
    /// - None. The operation does not modify players, grades, or any stored collection,
    ///   and does not write console output.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown when a managed player cannot be turned into a dashboard, such as a player with
    /// a non-positive student ID or one removed during the operation.
    /// </exception>
    IReadOnlyList<PlayerDashboard> GetAllDashboards();
}
