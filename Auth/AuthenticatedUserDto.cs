namespace ITCS_3112_Project.Auth;

// Carries only what the factory needs after login — no password data forwarded.
public class AuthenticatedUserDto
{
    public string Username { get; }
    public string DisplayName { get; }
    public StaffRole Role { get; }

    public AuthenticatedUserDto(StaffAccount account)
    {
        Username    = account.Username;
        DisplayName = account.DisplayName;
        Role        = account.Role;
    }
}
