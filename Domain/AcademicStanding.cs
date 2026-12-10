namespace ITCS_3112_Project.Domain;

using System.Collections.Generic;

public enum EligibilityCategory
{
    Eligible,
    ApproachingExhaustion, // 1 season remaining
    PendingFlag,           // Missed credit benchmark or redshirt review
    Exhausted              // 0 seasons remaining
}

public enum AcademicRiskLevel
{
    GoodStanding,
    Warning,               // Approaching GPA threshold
    AtRisk                 // Below minimum GPA or credit threshold
}

public class PlayerAcademicRecord
{
    public int StudentId { get; }
    public string PlayerName { get; }

    // Use Case 1: Eligibility tracking
    public int CollegeYearsCompleted { get; private set; }
    public bool IsRedshirt { get; private set; }
    public int RemainingEligibilityYears { get; private set; }
    public int CreditsCompleted { get; private set; }
    public int GamesPlayedThisSeason { get; private set; }
    public bool HasPendingFlag { get; private set; }
    public string FlagReason { get; private set; } = string.Empty;

    // Use Case 2: Academic standing tracking
    public double CurrentGpa { get; private set; }
    public int CurrentTermCredits { get; private set; }
    public AcademicRiskLevel RiskLevel { get; private set; } = AcademicRiskLevel.GoodStanding;
    public List<string> EarlyWarningFlags { get; } = new();

    public PlayerAcademicRecord(int studentId, string playerName, int remainingYears = 4)
    {
        StudentId = studentId;
        PlayerName = playerName;
        RemainingEligibilityYears = remainingYears;
    }

    public void UpdateEligibility(int collegeYears, bool isRedshirt, int remainingYears)
    {
        CollegeYearsCompleted = collegeYears;
        IsRedshirt = isRedshirt;
        RemainingEligibilityYears = remainingYears;
    }

    public void ApplyBenchmarkEvaluation(
        int creditsCompleted,
        int gamesPlayed,
        int updatedRemainingYears,
        bool updatedRedshirt,
        bool hasPendingFlag,
        string flagReason)
    {
        CreditsCompleted = creditsCompleted;
        GamesPlayedThisSeason = gamesPlayed;
        RemainingEligibilityYears = updatedRemainingYears;
        IsRedshirt = updatedRedshirt;
        HasPendingFlag = hasPendingFlag;
        FlagReason = flagReason;
    }

    public void UpdateAcademicStanding(
        double gpa,
        int termCredits,
        AcademicRiskLevel riskLevel,
        IEnumerable<string> flags)
    {
        CurrentGpa = gpa;
        CurrentTermCredits = termCredits;
        RiskLevel = riskLevel;
        EarlyWarningFlags.Clear();
        EarlyWarningFlags.AddRange(flags);
    }
}