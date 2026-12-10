namespace ITCS_3112_Project.Contracts;

using System;
using System.Collections.Generic;
using Domain;

/// <summary>
/// Defines CRUD operations and status management for players. Read-only lookup
/// (GetPlayer, GetAllPlayers) is declared by <see cref="IPlayerReader"/>, which this
/// interface extends so existing clients of IPlayerService are unaffected.
/// </summary>
public interface IPlayerService : IPlayerReader
{
    /// <summary>
    /// Adds a player to the managed player collection.
    /// </summary>
    /// <param name="player">The player to add.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the player is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when a player with the same student ID already exists.
    /// </exception>
    void AddPlayer(Player player);

    /// <summary>
    /// Updates an existing player using their student ID.
    /// </summary>
    /// <param name="studentID">The student ID of the player to update.</param>
    /// <param name="player">The updated player information.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the player is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when the student ID is invalid or no player with the specified ID exists.
    /// </exception>
    void UpdatePlayer(int studentID, Player player);

    /// <summary>
    /// Removes a player using their student ID.
    /// </summary>
    /// <param name="studentID">The student ID of the player to remove.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the student ID is invalid or no player with the specified ID exists.
    /// </exception>
    void RemovePlayer(int studentID);

    /// <summary>
    /// Updates the status of a player using their student ID.
    /// </summary>
    /// <param name="studentID">The student ID of the player whose status to update.</param>
    /// <param name="status">The new status to assign to the player.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the student ID is invalid or no player with the specified ID exists.
    /// </exception>
    void UpdatePlayerStatus(int studentID, PlayerStatus status);

    /// <summary>
    /// Retrieves all players that match a specific status.
    /// </summary>
    /// <param name="status">The status to filter players by.</param>
    /// <returns>A collection of players matching the specified status.</returns>
    List<Player> GetPlayersByStatus(PlayerStatus status);
}
