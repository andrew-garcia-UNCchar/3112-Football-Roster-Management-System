namespace ITCS_3112_Project.Domain;

using System;

/// <summary>
/// Represents an immutable snapshot of one player's information, status, and current grade
/// as of the moment the dashboard was built.
/// </summary>
public sealed class PlayerDashboard
{
    /// <summary>Gets the player's student ID.</summary>
    public int StudentId { get; }

    /// <summary>Gets the player's name.</summary>
    public string Name { get; }

    /// <summary>Gets the player's university email.</summary>
    public string UniversityEmail { get; }

    /// <summary>Gets the player's phone number.</summary>
    public string PhoneNumber { get; }

    /// <summary>Gets whether the player is eligible to play.</summary>
    public bool EligibilityStatus { get; }

    /// <summary>Gets the title of the player's position, or null if unassigned.</summary>
    public string? PositionTitle { get; }

    /// <summary>Gets the name of the player's coach, or null if unassigned.</summary>
    public string? CoachName { get; }

    /// <summary>Gets the player's status at the time the dashboard was built.</summary>
    public PlayerStatus Status { get; }

    /// <summary>Gets the player's current grade, or null when the player has not been graded.</summary>
    public PerformanceGrade? Grade { get; }

    /// <summary>
    /// Gets display text for the grade: the score and letter, or "Not graded" when no grade exists.
    /// </summary>
    public string GradeText => Grade is null ? "Not graded" : $"{Grade.Score} ({Grade.Letter})";

    /// <summary>
    /// Creates a dashboard snapshot.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="studentId"/> is not positive, or when
    /// <paramref name="name"/>, <paramref name="universityEmail"/>, or
    /// <paramref name="phoneNumber"/> is empty.
    /// </exception>
    public PlayerDashboard(
        int studentId,
        string name,
        string universityEmail,
        string phoneNumber,
        bool eligibilityStatus,
        string? positionTitle,
        string? coachName,
        PlayerStatus status,
        PerformanceGrade? grade)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException("Student ID must be positive.", nameof(studentId));
        }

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
        PositionTitle = positionTitle;
        CoachName = coachName;
        Status = status;
        Grade = grade;
    }
}
