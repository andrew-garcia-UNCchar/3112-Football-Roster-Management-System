namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;

public class PlayerEligibilityService : IPlayerEligibilityService
{
    private readonly IAcademicRecordRepository _recordRepo;
    private readonly IPlayerReader _playerReader;

    public PlayerEligibilityService(IAcademicRecordRepository recordRepo, IPlayerReader playerReader)
    {
        _recordRepo = recordRepo ?? throw new ArgumentNullException(nameof(recordRepo));
        _playerReader = playerReader ?? throw new ArgumentNullException(nameof(playerReader));
    }

    public void LogPlayerEligibility(int studentId, int collegeYears, bool isRedshirt, int remainingYears)
    {
        if (collegeYears < 0)
            throw new ArgumentOutOfRangeException(nameof(collegeYears), "College years cannot be negative.");
        if (remainingYears < 0 || remainingYears > 5)
            throw new ArgumentOutOfRangeException(nameof(remainingYears), "Remaining eligibility years must be between 0 and 5.");

        Player player = _playerReader.GetPlayer(studentId);
        PlayerAcademicRecord record = GetOrCreateRecord(player);

        record.UpdateEligibility(collegeYears, isRedshirt, remainingYears);
        player.SetEligibilityStatus(remainingYears > 0);
        _recordRepo.Save(record);
    }

    public void EvaluateBenchmarks(
        int studentId,
        int creditsCompleted,
        int gamesPlayed,
        int participationCap = 4,
        int requiredCreditsPerYear = 24)
    {
        if (creditsCompleted < 0)
            throw new ArgumentOutOfRangeException(nameof(creditsCompleted), "Credits completed cannot be negative.");
        if (gamesPlayed < 0)
            throw new ArgumentOutOfRangeException(nameof(gamesPlayed), "Games played cannot be negative.");

        Player player = _playerReader.GetPlayer(studentId);
        PlayerAcademicRecord record = GetOrCreateRecord(player);

        int remaining = record.RemainingEligibilityYears;
        bool isRedshirt = record.IsRedshirt;
        bool hasFlag = false;
        var reasons = new List<string>();

        // 1. Season participation cap check (exceeding cap burns a year of eligibility)
        if (gamesPlayed > participationCap && remaining > 0)
        {
            remaining--;
            isRedshirt = false;
        }
        else if (gamesPlayed <= participationCap && !isRedshirt)
        {
            hasFlag = true;
            reasons.Add($"Played {gamesPlayed}/{participationCap} cap games (pending redshirt review)");
        }

        // 2. Credit hour benchmark check
        int requiredCredits = record.CollegeYearsCompleted * requiredCreditsPerYear;
        if (creditsCompleted < requiredCredits)
        {
            hasFlag = true;
            reasons.Add($"Credit benchmark shortfall ({creditsCompleted}/{requiredCredits} credits)");
        }

        record.ApplyBenchmarkEvaluation(
            creditsCompleted,
            gamesPlayed,
            remaining,
            isRedshirt,
            hasFlag,
            reasons.Count > 0 ? string.Join("; ", reasons) : "Meets all eligibility benchmarks");

        player.SetEligibilityStatus(remaining > 0 && creditsCompleted >= requiredCredits);
        _recordRepo.Save(record);
    }

    public IReadOnlyList<EligibilityReportEntry> GenerateEligibilityReport()
    {
        var report = new List<EligibilityReportEntry>();

        foreach (PlayerAcademicRecord record in _recordRepo.GetAll())
        {
            EligibilityCategory category = record.RemainingEligibilityYears <= 0
                ? EligibilityCategory.Exhausted
                : record.HasPendingFlag
                    ? EligibilityCategory.PendingFlag
                    : record.RemainingEligibilityYears == 1
                        ? EligibilityCategory.ApproachingExhaustion
                        : EligibilityCategory.Eligible;

            report.Add(new EligibilityReportEntry
            {
                StudentId = record.StudentId,
                PlayerName = record.PlayerName,
                CollegeYearsCompleted = record.CollegeYearsCompleted,
                IsRedshirt = record.IsRedshirt,
                RemainingYears = record.RemainingEligibilityYears,
                Status = category,
                Notes = string.IsNullOrWhiteSpace(record.FlagReason)
                    ? "In good eligibility standing"
                    : record.FlagReason
            });
        }

        return report.AsReadOnly();
    }

    private PlayerAcademicRecord GetOrCreateRecord(Player player)
    {
        PlayerAcademicRecord? existing = _recordRepo.GetByStudentId(player.StudentId);
        if (existing != null) return existing;

        var created = new PlayerAcademicRecord(player.StudentId, player.Name);
        _recordRepo.Save(created);
        return created;
    }
}