namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;

public class AcademicStandingService : IAcademicStandingService
{
    private readonly IAcademicRecordRepository _recordRepo;
    private readonly IPlayerReader _playerReader;

    private const double MinimumRequiredGpa = 2.0;
    private const double WarningGpaThreshold = 2.3;
    private const int MinimumTermCredits = 12;

    public AcademicStandingService(IAcademicRecordRepository recordRepo, IPlayerReader playerReader)
    {
        _recordRepo = recordRepo ?? throw new ArgumentNullException(nameof(recordRepo));
        _playerReader = playerReader ?? throw new ArgumentNullException(nameof(playerReader));
    }

    public void LogAcademicStanding(int studentId, double gpa, int currentTermCredits)
    {
        if (gpa < 0.0 || gpa > 4.0)
            throw new ArgumentOutOfRangeException(nameof(gpa), "GPA must be between 0.0 and 4.0.");
        if (currentTermCredits < 0)
            throw new ArgumentOutOfRangeException(nameof(currentTermCredits), "Term credits cannot be negative.");

        Player player = _playerReader.GetPlayer(studentId);
        PlayerAcademicRecord record = _recordRepo.GetByStudentId(studentId)
            ?? new PlayerAcademicRecord(player.StudentId, player.Name);

        var flags = new List<string>();

        if (gpa < MinimumRequiredGpa)
        {
            flags.Add($"CRITICAL: GPA ({gpa:F2}) is below minimum threshold ({MinimumRequiredGpa:F2}).");
        }
        else if (gpa < WarningGpaThreshold)
        {
            flags.Add($"WARNING: GPA ({gpa:F2}) is approaching minimum threshold ({MinimumRequiredGpa:F2}).");
        }

        if (currentTermCredits < MinimumTermCredits)
        {
            flags.Add($"CREDIT THRESHOLD: Enrolled in {currentTermCredits} credits (minimum {MinimumTermCredits} required).");
        }

        AcademicRiskLevel riskLevel = flags.Any(f => f.StartsWith("CRITICAL") || f.StartsWith("CREDIT THRESHOLD"))
            ? AcademicRiskLevel.AtRisk
            : flags.Count > 0
                ? AcademicRiskLevel.Warning
                : AcademicRiskLevel.GoodStanding;

        record.UpdateAcademicStanding(gpa, currentTermCredits, riskLevel, flags);
        _recordRepo.Save(record);
    }

    public IReadOnlyList<WeeklyAcademicProgressReport> GetWeeklyAcademicProgressReport()
    {
        return _recordRepo.GetAll()
            .Select(r => new WeeklyAcademicProgressReport
            {
                StudentId = r.StudentId,
                PlayerName = r.PlayerName,
                Gpa = r.CurrentGpa,
                EnrolledCredits = r.CurrentTermCredits,
                RiskLevel = r.RiskLevel,
                ActiveFlags = r.EarlyWarningFlags.AsReadOnly()
            })
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<WeeklyAcademicProgressReport> GetEarlyWarningReports()
    {
        return GetWeeklyAcademicProgressReport()
            .Where(r => r.RiskLevel != AcademicRiskLevel.GoodStanding)
            .ToList()
            .AsReadOnly();
    }
}