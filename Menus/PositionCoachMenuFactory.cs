namespace ITCS_3112_Project.Menus;

using ITCS_3112_Project.Auth;

public class PositionCoachMenuFactory : StaffMenuFactory
{
    protected override IStaffMenu CreateMenu(AuthenticatedUserDto user) => new PositionCoachMenu(user);
}
