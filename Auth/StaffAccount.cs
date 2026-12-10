namespace ITCS_3112_Project.Auth;

public class StaffAccount
{
    public string Username { get; }
    // Plain-text password for demonstration purposes only.
    public string Password { get; }
    public StaffRole Role { get; }
    public string DisplayName { get; }

    public StaffAccount(string username, string password, StaffRole role, string displayName)
    {
        Username    = username;
        Password    = password;
        Role        = role;
        DisplayName = displayName;
    }
}
