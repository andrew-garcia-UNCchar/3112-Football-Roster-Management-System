namespace ITCS_3112_Project.Menus;

using ITCS_3112_Project.Auth;
using ITCS_3112_Project.Contracts;

public class AcademicAdvisorMenuFactory : StaffMenuFactory
{
    private readonly IPlayerEligibilityService? _eligibilityService;
    private readonly IAcademicStandingService? _standingService;

    public AcademicAdvisorMenuFactory(
        IPlayerEligibilityService? eligibilityService = null,
        IAcademicStandingService? standingService = null)
    {
        _eligibilityService = eligibilityService;
        _standingService = standingService;
    }

    protected override IStaffMenu CreateMenu(AuthenticatedUserDto user)
        => new AcademicAdvisorMenu(user, _eligibilityService, _standingService);
}