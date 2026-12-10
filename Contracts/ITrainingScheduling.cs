namespace ITCS_3112_Project.Contracts;

using Domain;

/// <summary>
/// Defines the use-case contract for scheduling training sessions.
/// </summary>

public interface ITrainingScheduling
{
    /// <summary>
    /// Creates and stores a training session for selected coaches and players.
    /// </summary>
    /// <param name="coachIds">
    /// A non-null, nonempty list of distinct positive IDs identifying
    /// coaches in the scheduling service's available coach collection.
    /// </param>
    /// <param name="playerIds">
    /// A non-null, nonempty list of distinct positive student IDs
    /// identifying players registered with IPlayerService.
    /// </param>
    /// <param name="scheduledAt">
    /// The requested date and time. Must be later than the current time.
    /// </param>
    /// <returns>
    /// The newly stored TrainingSession containing the selected coaches,
    /// selected players, and requested date and time.
    /// </returns>
    /// <remarks>
    /// Preconditions:
    /// - Both selection lists must be non-null and contain at least one ID.
    /// - IDs must be positive and distinct within each list.
    /// - Every selected coach and player must exist.
    /// - scheduledAt must represent a future date and time.
    ///
    /// Postconditions:
    /// - One new session is stored and returned after a successful request.
    /// - The session contains the selected participants and requested time.
    /// - Existing player and coach information and assignments are unchanged.
    ///
    /// Expected failures:
    /// - ArgumentNullException when either selection list is null.
    /// - ArgumentException when either list is empty, contains invalid or
    ///   duplicate IDs, or identifies a participant who cannot be found.
    /// - ArgumentOutOfRangeException when scheduledAt is not in the future.
    ///
    /// Observable side effects:
    /// - A successful request adds one session through the session repository.
    /// - A rejected validation or lookup request does not store a session.
    /// - The operation does not modify the caller's selection lists.
    /// - The operation does not write console output.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// Thrown when coachIds or playerIds is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when selections are empty, contain invalid or duplicate IDs,
    /// or include a coach or player who cannot be found.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when scheduledAt is equal to or earlier than the current time.
    /// </exception>
    TrainingSession ScheduleSession(
        List<int> coachIds,
        List<int> playerIds,
        DateTime scheduledAt);
}