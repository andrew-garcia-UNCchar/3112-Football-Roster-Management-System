namespace ITCS_3112_Project.Contracts;

using System;
using System.Collections.Generic;
using Domain;

/// <summary>
/// Defines read-only lookup of players for clients that only need to view them.
/// </summary>
public interface IPlayerReader
{
    /// <summary>
    /// Retrieves a player using their student ID.
    /// </summary>
    /// <param name="studentID">The student ID of the player to retrieve.</param>
    /// <returns>The player with the specified student ID.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the student ID is invalid or no player with the specified ID exists.
    /// </exception>
    Player GetPlayer(int studentID);

    /// <summary>
    /// Retrieves all players currently managed by the service.
    /// </summary>
    /// <returns>
    /// A new collection containing all managed players. Adding or removing entries in the
    /// returned collection does not change the managed player collection.
    /// </returns>
    List<Player> GetAllPlayers();
}
