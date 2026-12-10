namespace ITCS_3112_Project.Auth;

// Identity of a logged-in player. Carries no password data.
// Services that accept this type can only be called with a successful player login.
public class AuthenticatedPlayerDto
{
    public string Username { get; }
    public string DisplayName { get; }
    public int StudentId { get; }

    public AuthenticatedPlayerDto(PlayerAccount account)
    {
        Username    = account.Username;
        DisplayName = account.DisplayName;
        StudentId   = account.StudentId;
    }
}
