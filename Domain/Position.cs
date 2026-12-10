namespace ITCS_3112_Project.Domain;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Represents a roster position, the coach responsible for it, and the players assigned to it
/// </summary>
public class Position
{
    private readonly List<Player> _players = new();

    /// <summary>
    /// Gets the position's title
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Gets the coach responsible for this position, or null if not yet assigned.
    /// </summary>
    public Coach? Coach { get; private set; }

    /// <summary>
    /// Gets a read-only view of the players currently assigned to this position
    /// </summary>
    public IReadOnlyList<Player> Players => _players.AsReadOnly();

    /// <summary>
    /// Creates a new position with the given title
    /// </summary>
    /// <param name="title">The position's title</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="title"/> is empty</exception>
    public Position(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.", nameof(title));
        }

        Title = title;
    }

    /// <summary>
    /// Assigns the coach responsible for this position
    /// </summary>
    /// <param name="coach">The coach to assign to this position</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="coach"/> is null</exception>
    public void SetCoach(Coach coach)
    {
        Coach = coach ?? throw new ArgumentNullException(nameof(coach));
    }

    /// <summary>
    /// Adds a player to this position's roster
    /// </summary>
    /// <param name="player">The player to add</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="player"/> is null</exception>
    /// <exception cref="ArgumentException">Thrown when the player is already assigned to this position</exception>
    public void AddPlayer(Player player)
    {
        if (player is null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        if (_players.Any(p => p.StudentId == player.StudentId))
        {
            throw new ArgumentException("Player is already assigned to this position.", nameof(player));
        }

        _players.Add(player);
    }

    /// <summary>
    /// Removes a player from this position's roster
    /// </summary>
    /// <param name="player">The player to remove</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="player"/> is null</exception>
    /// <exception cref="ArgumentException">Thrown when the player is not assigned to this position</exception>
    public void RemovePlayer(Player player)
    {
        if (player is null)
        {
            throw new ArgumentNullException(nameof(player));
        }

        var existing = _players.FirstOrDefault(p => p.StudentId == player.StudentId);
        if (existing is null)
        {
            throw new ArgumentException("Player is not assigned to this position.", nameof(player));
        }

        _players.Remove(existing);
    }

    public enum Positions
    {
        Quarterback,
        Lineman,
        Receiver,
        RunningBack
    }
}
