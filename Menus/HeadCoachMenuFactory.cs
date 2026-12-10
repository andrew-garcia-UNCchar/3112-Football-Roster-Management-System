namespace ITCS_3112_Project.Menus;

using ITCS_3112_Project.Auth;
using ITCS_3112_Project.Contracts;

public class HeadCoachMenuFactory : StaffMenuFactory
{
    private readonly IPlayerEligibilityService? _eligibilityService;
    private readonly IAcademicStandingService? _standingService;

    public HeadCoachMenuFactory(
        IPlayerEligibilityService? eligibilityService = null,
        IAcademicStandingService? standingService = null)
    {
        _eligibilityService = eligibilityService;
        _standingService = standingService;
    }

    protected override IStaffMenu CreateMenu(AuthenticatedUserDto user)
        => new HeadCoachMenu(user, _eligibilityService, _standingService);
}