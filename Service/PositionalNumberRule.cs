namespace ITCS_3112_Project.Rules;

using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;

public class PositionalNumberRule : IPlayerNumberRule
{
    public RuleResult Validate(Player player, int requestedNumber)
    {
        if (requestedNumber < 1 || requestedNumber > 99)
        {
            return RuleResult.Failure("Jersey number must be between 1 and 99.");
        }

        string? positionTitle = player.Position?.Title;

        if (positionTitle == "Quarterback" && (requestedNumber < 1 || requestedNumber > 19))
        {
            return RuleResult.Failure("Quarterbacks must wear numbers 1-19.");
        }

        if (positionTitle == "Running Back" && (requestedNumber < 1 || requestedNumber > 49))
        {
            return RuleResult.Failure("Running Backs must wear numbers 1-49.");
        }

        if (positionTitle == "Wide Receiver" && (requestedNumber < 1 || requestedNumber > 49) && (requestedNumber < 80 || requestedNumber > 89))
        {
            return RuleResult.Failure("Wide Receivers must wear numbers 1-49 or 80-89.");
        }

        if (positionTitle == "Lineman" && (requestedNumber < 50 || requestedNumber > 79))
        {
            return RuleResult.Failure("Linemen must wear numbers 50-79.");
        }

        return RuleResult.Success();
    }
}