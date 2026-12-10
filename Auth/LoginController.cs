namespace ITCS_3112_Project.Auth;

using System;
using System.Collections.Generic;
using ITCS_3112_Project.Menus;

/*
 * Factory Method Pattern (Creational) — integration point.
 *
 * The dictionary maps each StaffRole to its ConcreteCreator so selecting
 * the right factory is an O(1) lookup instead of a switch statement.
 * Adding a new role only requires a new enum value, IStaffMenu subclass,
 * StaffMenuFactory subclass, and one dictionary entry — LoginController
 * itself is never modified.
 */

public class LoginController
{
    private readonly IReadOnlyDictionary<string, StaffAccount> _accounts;

    private readonly Dictionary<StaffRole, StaffMenuFactory> _factories = new()
    {
        { StaffRole.HeadCoach,       new HeadCoachMenuFactory()       },
        { StaffRole.PositionCoach,   new PositionCoachMenuFactory()   },
        { StaffRole.AcademicAdvisor, new AcademicAdvisorMenuFactory() }
    };

    public LoginController(IReadOnlyDictionary<string, StaffAccount> accounts)
    {
        _accounts = accounts;
    }

    public void Login()
    {
        Console.WriteLine("=== Roster Management System — Staff Login ===");

        for (int attempt = 1; attempt <= 3; attempt++)
        {
            Console.Write("Username: ");
            string username = Console.ReadLine()?.Trim() ?? string.Empty;

            Console.Write("Password: ");
            string password = Console.ReadLine()?.Trim() ?? string.Empty;

            if (_accounts.TryGetValue(username, out StaffAccount? account)
                && account.Password == password)
            {
                var userDto = new AuthenticatedUserDto(account);
                Console.WriteLine($"\nLogin successful. Role: {userDto.Role}");

                // Factory Method dispatch — no switch statement on role.
                IStaffMenu menu = _factories[userDto.Role].GetMenu(userDto);
                menu.DisplayMenu();
                return;
            }

            Console.WriteLine($"Invalid credentials. {3 - attempt} attempt(s) remaining.\n");
        }

        Console.WriteLine("Too many failed attempts. Access denied.");
    }
}
