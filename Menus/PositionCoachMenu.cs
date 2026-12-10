namespace ITCS_3112_Project.Menus;

using ITCS_3112_Project.Auth;

public class PositionCoachMenu : IStaffMenu
{
    private readonly AuthenticatedUserDto _user;

    public PositionCoachMenu(AuthenticatedUserDto user)
    {
        _user = user;
    }

    public void DisplayMenu()
    {
        Console.WriteLine($"\n=== Position Coach Dashboard — Welcome, {_user.DisplayName} ===");
        Console.WriteLine("  [1] View My Position's Roster");
        Console.WriteLine("  [2] Update Player Status");
        Console.WriteLine("  [3] View Player Dashboards (My Position)");
        Console.WriteLine("  [4] Schedule Training Session");
        Console.WriteLine("  [0] Log Out");
    }
}
