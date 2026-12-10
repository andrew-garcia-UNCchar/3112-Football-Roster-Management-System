namespace ITCS_3112_Project.Domain;

using System;

/// <summary>
/// Represents a football player with an assigned coach, position, and status
/// </summary>
public class Player
{
    /// <summary>
    /// Gets the player's unique studentId
    /// </summary>
    public int StudentId { get; }

    /// <summary>
    /// Gets the player's name
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the player's email address
    /// </summary>
    public string UniversityEmail { get; private set; }

    /// <summary>
    /// Gets the player's phone number
    /// </summary>
    public string PhoneNumber { get; private set; }

    /// <summary>
    /// Gets the player's eligibility to play
    /// </summary>
    public bool EligibilityStatus { get; private set;}

    /// <summary>
    /// Gets the position this player is currently assigned to, or null if not yet assigned
    /// </summary>
    public Position? Position { get; private set; }

    /// <summary>
    /// Gets the coach this player currently reports to, or null if not yet assigned
    /// </summary>
    public Coach? Coach { get; private set; }

    /// <summary>
    /// Gets the current availability or health status of the player
    /// </summary>
    public PlayerStatus Status { get; private set; }
    
    /// <summary>
    /// Gets the current number assignment for a player, or null if not yet assigned
    /// </summary>
    public int? JerseyNumber { get; private set; }
    
    
    
    /// <summary>
    /// Creates a new player with the required identifying, contact, and eligibility information
    /// </summary>
    /// <param name="studentId">The player's studentId</param>
    /// <param name="name">The player's full name</param>
    /// <param name="universityEmail">The player's email</param>
    /// <param name="phoneNumber">The player's phone number</param>
    /// <param name="eligibilityStatus">The player's eligibility to play</param>
    /// <param name="status">The player's initial status (defaults to Healthy)</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="name"/>, <paramref name="universityEmail"/>,
    /// or <paramref name="phoneNumber"/> is empty
    /// </exception>
    public Player(
        int studentId,
        string name,
        string universityEmail,
        string phoneNumber,
        bool eligibilityStatus,
        PlayerStatus status = PlayerStatus.Healthy)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(universityEmail))
        {
            throw new ArgumentException("University email cannot be empty.", nameof(universityEmail));
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new ArgumentException("Phone number cannot be empty.", nameof(phoneNumber));
        }

        StudentId = studentId;
        Name = name;
        UniversityEmail = universityEmail;
        PhoneNumber = phoneNumber;
        EligibilityStatus = eligibilityStatus;
        Status = status;
    }

    /// <summary>
    /// Assigns the position this player currently plays
    /// </summary>
    /// <param name="position">The position to assign to this player</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="position"/> is null</exception>
    public void SetPosition(Position position)
    {
        Position = position ?? throw new ArgumentNullException(nameof(position));
    }

    /// <summary>
    /// Assigns the coach this player currently reports to
    /// </summary>
    /// <param name="coach">The coach to assign to this player</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="coach"/> is null</exception>
    public void SetCoach(Coach coach)
    {
        Coach = coach ?? throw new ArgumentNullException(nameof(coach));
    }

    /// <summary>
    /// Updates the player's current health/availability status
    /// </summary>
    /// <param name="status">The new status to assign to this player</param>
    public void SetStatus(PlayerStatus status)
    {
        Status = status;
    }
    
    /// <summary>
    /// Assigns or clears the jersey number for this player
    /// </summary>
    /// <param name="jerseyNumber">The jersey number to assign (1-99), or null to unassign</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="jerseyNumber"/> is outside 1-99</exception>
    public void SetJerseyNumber(int? jerseyNumber)
    {
        if (jerseyNumber.HasValue && (jerseyNumber.Value < 1 || jerseyNumber.Value > 99))
        {
            throw new ArgumentOutOfRangeException(nameof(jerseyNumber), "Jersey number must be between 1 and 99.");
        }

        JerseyNumber = jerseyNumber;
    }
    
    public void SetEligibilityStatus(bool isEligible)
    {
        EligibilityStatus = isEligible;
    }
}