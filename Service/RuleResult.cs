namespace ITCS_3112_Project.Rules;

public class RuleResult
{
    public bool IsSuccess { get; }
    public string ErrorMessage { get; }

    private RuleResult(bool isSuccess, string errorMessage)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }

    public static RuleResult Success() => new RuleResult(true, string.Empty);
    public static RuleResult Failure(string message) => new RuleResult(false, message);
}