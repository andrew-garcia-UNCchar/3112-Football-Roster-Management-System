namespace ITCS_3112_Project.Contracts;

using System.Collections.Generic;
using ITCS_3112_Project.Domain;

public interface IPlayerEligibilityService
{
    void LogPlayerEligibility(int studentId, int collegeYears, bool isRedshirt, int remainingYears);
    void EvaluateBenchmarks(
        int studentId,
        int creditsCompleted,
        int gamesPlayed,
        int participationCap = 4,
        int requiredCreditsPerYear = 24);
    IReadOnlyList<EligibilityReportEntry> GenerateEligibilityReport();
}