namespace ITCS_3112_Project.Auth;

using System;

// Login account for a player. Kept separate from StaffAccount because a player is
// identified by their StudentId rather than by a staff role.
public class PlayerAccount
{
    public string Username { get; }
    // Plain-text password for demonstration purposes only.
    public string Password { get; }
    public int StudentId { get; }
    public string DisplayName { get; }

    public PlayerAccount(string username, string password, int studentId, string displayName)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username cannot be empty.", nameof(username));
        }

        if (studentId <= 0)
        {
            throw new ArgumentException("Student ID must be positive.", nameof(studentId));
        }

        Username    = username;
        Password    = password;
        StudentId   = studentId;
        DisplayName = displayName;
    }
}
