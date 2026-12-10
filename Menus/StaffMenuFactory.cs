namespace ITCS_3112_Project.Menus;

using ITCS_3112_Project.Auth;

/*
 * Factory Method Pattern (Creational) — Gang of Four, p. 107
 *
 * Creator:           StaffMenuFactory  (this class)
 * Product:           IStaffMenu
 * ConcreteCreators:  HeadCoachMenuFactory, PositionCoachMenuFactory, AcademicAdvisorMenuFactory
 * ConcreteProducts:  HeadCoachMenu, PositionCoachMenu, AcademicAdvisorMenu
 *
 * Design problem addressed:
 *   Without this pattern, LoginController would switch on StaffRole to new up
 *   the right menu — coupling it to every concrete menu class and requiring
 *   edits for each new role (Open/Closed violation).
 */

public abstract class StaffMenuFactory
{
    // Subclasses override this to decide which concrete IStaffMenu to create.
    protected abstract IStaffMenu CreateMenu(AuthenticatedUserDto user);

    public IStaffMenu GetMenu(AuthenticatedUserDto user)
    {
        return CreateMenu(user);
    }
}
