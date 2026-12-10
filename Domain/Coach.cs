namespace ITCS_3112_Project.Domain;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Represents a football coach responsible for one position and the players assigned to it
/// </summary>
public class Coach
{
    /// <summary>
    /// Gets the coach's ID
    /// </summary>
    public int CoachId { get; }

    /// <summary>
    /// Gets the coach's name
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Gets the coach's email
    /// </summary>
    public string UniversityEmail { get; private set; }

    /// <summary>
    /// Gets the coach's phone number
    /// </summary>
    public string PhoneNumber { get; private set; }

    /// <summary>
    /// Gets the position this coach is responsible for, or null if not yet assigned.
    /// </summary>
    public Position? Position { get; private set; }

    /// <summary>
    /// Creates a new coach with the required identifying and contact information
    /// </summary>
    /// <param name="coachId">The coach's Id</param>
    /// <param name="name">The coach's full name</param>
    /// <param name="universityEmail">The coach's email</param>
    /// <param name="phoneNumber">The coach's phone number</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="name"/>, <paramref name="universityEmail"/>,
    /// or <paramref name="phoneNumber"/> is empty.
    /// </exception>
    public Coach(int coachId, string name, string universityEmail, string phoneNumber)
    {
        CoachId = coachId;
        SetContactInfo(name, universityEmail, phoneNumber);
    }

    /// <summary>
    /// Validates and updates the coach's contact information
    /// </summary>
    /// <param name="name">The coach's full name</param>
    /// <param name="universityEmail">The coach's university email</param>
    /// <param name="phoneNumber">The coach's phone number</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="name"/>, <paramref name="universityEmail"/>,
    /// or <paramref name="phoneNumber"/> is empty.
    /// </exception>
    public void SetContactInfo(string name, string universityEmail, string phoneNumber)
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

        Name = name;
        UniversityEmail = universityEmail;
        PhoneNumber = phoneNumber;
    }

    /// <summary>
    /// Assigns the position this coach is responsible for
    /// </summary>
    /// <param name="position">The position to assign to this coach</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="position"/> is null</exception>
    public void SetPosition(Position position)
    {
        Position = position ?? throw new ArgumentNullException(nameof(position));
    }

    private readonly List<CoachAvailability> _availability = new();
    
    public IReadOnlyList<CoachAvailability> Availability => _availability.AsReadOnly();

    public void AddAvailability(CoachAvailability availability)
    {
        ArgumentNullException.ThrowIfNull(availability);

        if (availability.Start <= DateTime.Now)
        {
            throw new ArgumentException("Availability start must start in the future.");
        }

        if (_availability.Any(block => block.Overlaps(availability)))
        {
            throw new ArgumentException("Availability overlaps an existing time block.");
        }
        
        _availability.Add(availability);
    }

    public bool IsAvailableAt(DateTime time)
    {
        return _availability.Any(block => block.Contains(time));
    }
}
