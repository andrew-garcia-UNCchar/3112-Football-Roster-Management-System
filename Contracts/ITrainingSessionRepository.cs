namespace ITCS_3112_Project.Contracts;

using Domain;

/// <summary>
/// Defines storage operations for accepted training sessions.
/// </summary>

public interface ITrainingSessionRepository
{
    /// <summary>
    /// Adds a training session to the stored collection.
    /// </summary>
    /// <param name="session">
    /// Non-null, valid TrainingSession whose ID is not already stored.
    /// </param>
    /// <remarks>
    /// Preconditions:
    /// - session must be non-null and satisfy its domain invariants.
    /// - No stored session may have the same ID.
    ///
    /// Postconditions:
    /// - The supplied session is stored once and appears in GetAll().
    /// - Previously stored sessions remain unchanged.
    ///
    /// Expected failures:
    /// - ArgumentNullException when session is null.
    /// - ArgumentException when its ID is already stored.
    ///
    /// Observable side effects:
    /// - Adds one session to storage.
    /// - A rejected addition leaves the stored collection unchanged.
    /// - Does not modify player or coach information.
    /// </remarks>
    /// <exception cref="ArgumentNullException">
    /// Thrown when session is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when a session with the same ID is already stored.
    /// </exception>
    void Add(TrainingSession session);

    /// <summary>
    /// Retrieves all stored training sessions.
    /// </summary>
    /// <returns>
    /// A non-null, read-only snapshot of the stored session collection.
    /// Returns an empty collection when no sessions are stored.
    /// Contains the stored session objects, not deep copies.
    /// </returns>
    /// <remarks>
    /// Preconditions:
    /// - None.
    ///
    /// Postconditions:
    /// - The result contains all sessions stored at the time of the call.
    /// - Callers cannot add or remove entries through the returned collection.
    /// - Later additions to storage do not change the returned snapshot.
    ///
    /// Expected failures:
    /// - None during normal operation.
    ///
    /// Observable side effects:
    /// - None. This operation does not modify stored sessions or participants.
    /// </remarks>
    IReadOnlyList<TrainingSession> GetAll();
    
    
    /// <summary>
    /// Retrive specific training session by its Id.
    /// </summary>
    /// <param name="sessionId"></param>
    /// <returns>A non-null, greater than one, int training session id</returns>
    TrainingSession GetById(Guid sessionId);
    
    void Update(TrainingSession session);
}