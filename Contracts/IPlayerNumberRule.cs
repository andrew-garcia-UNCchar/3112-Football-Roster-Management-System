namespace ITCS_3112_Project.Contracts;

using ITCS_3112_Project.Domain;
using ITCS_3112_Project.Rules;

public interface IPlayerNumberRule
{
    RuleResult Validate(Player player, int requestedNumber);
}