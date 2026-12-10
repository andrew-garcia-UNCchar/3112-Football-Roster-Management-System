namespace ITCS_3112_Project.Auth;

using System;
using System.Collections.Generic;

// Authenticates players against the stored player accounts.
// Separate from the staff LoginController so player identity (StudentId)
// never mixes with staff roles.
public class PlayerLoginController
{
    private readonly IReadOnlyDictionary<string, PlayerAccount> _accounts;

    public PlayerLoginController(IReadOnlyDictionary<string, PlayerAccount> accounts)
    {
        _accounts = accounts ?? throw new ArgumentNullException(nameof(accounts));
    }

    // Returns the authenticated player, or null when the credentials are invalid.
    public AuthenticatedPlayerDto? Login(string username, string password)
    {
        if (_accounts.TryGetValue(username.Trim(), out PlayerAccount? account)
            && account.Password == password)
        {
            return new AuthenticatedPlayerDto(account);
        }

        return null;
    }
}
