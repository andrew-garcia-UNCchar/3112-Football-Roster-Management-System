namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

/// <summary>
/// Implementation of <see cref="IPlayerService"/> that manages a collection of players
/// </summary>
public class PlayerRepository : IPlayerService
{
    private readonly List<Player> _players = new();

    /// <inheritdoc />
    public void AddPlayer(Player player)
    {
        if (player is null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        if (_players.Any(p => p.StudentId == player.StudentId))
        {
            throw new ArgumentException($"A player with student ID {player.StudentId} already exists.", nameof(player));
        }

        _players.Add(player);
    }

    /// <inheritdoc />
    public Player GetPlayer(int studentID)
    {
        return FindPlayerOrThrow(studentID);
    }

    /// <inheritdoc />
    public List<Player> GetAllPlayers()
    {
        // Returns a new list so callers cannot add or remove players
        // from the service's internal collection
        return new List<Player>(_players);
    }

    /// <inheritdoc />
    public void UpdatePlayer(int studentID, Player player)
    {
        if (player is null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        var existing = FindPlayerOrThrow(studentID);
        
        if (player.Position is not null)
        {
            existing.SetPosition(player.Position);
        }

        if (player.Coach is not null)
        {
            existing.SetCoach(player.Coach);
        }

        existing.SetStatus(player.Status);
    }

    /// <inheritdoc />
    public void RemovePlayer(int studentID)
    {
        var existing = FindPlayerOrThrow(studentID);
        _players.Remove(existing);
    }

    /// <inheritdoc />
    public void UpdatePlayerStatus(int studentID, PlayerStatus status)
    {
        var existing = FindPlayerOrThrow(studentID);
        existing.SetStatus(status);
    }

    /// <inheritdoc />
    public List<Player> GetPlayersByStatus(PlayerStatus status)
    {
        return _players.Where(p => p.Status == status).ToList();
    }

    private Player FindPlayerOrThrow(int studentID)
    {
        var player = _players.FirstOrDefault(p => p.StudentId == studentID);
        if (player is null)
        {
            throw new ArgumentException($"No player found with student ID {studentID}.", nameof(studentID));
        }

        return player;
    }
}