namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using ITCS_3112_Project.Auth;
using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;

// Use case: View my personal player summary.
// Gathers a player's own grade, health status, eligibility, academic standing and
// upcoming training sessions into a PlayerSelfViewDto. Depends only on abstractions,
// reusing the existing eligibility and academic services instead of recomputing their logic.
public sealed class PlayerSelfViewService : IPlayerSelfViewService
{
    private readonly IPlayerReader _playerReader;
    private readonly IPerformanceGradeReader _gradeReader;
    private readonly IPlayerEligibilityService _eligibilityService;
    private readonly IAcademicStandingService _standingService;
    private readonly ITrainingSessionRepository _sessionRepository;

    public PlayerSelfViewService(
        IPlayerReader playerReader,
        IPerformanceGradeReader gradeReader,
        IPlayerEligibilityService eligibilityService,
        IAcademicStandingService standingService,
        ITrainingSessionRepository sessionRepository)
    {
        _playerReader       = playerReader ?? throw new ArgumentNullException(nameof(playerReader));
        _gradeReader        = gradeReader ?? throw new ArgumentNullException(nameof(gradeReader));
        _eligibilityService = eligibilityService ?? throw new ArgumentNullException(nameof(eligibilityService));
        _standingService    = standingService ?? throw new ArgumentNullException(nameof(standingService));
        _sessionRepository  = sessionRepository ?? throw new ArgumentNullException(nameof(sessionRepository));
    }

    public PlayerSelfViewDto GetMySummary(AuthenticatedPlayerDto requester, int requestedStudentId)
    {
        ArgumentNullException.ThrowIfNull(requester);

        if (requestedStudentId != requester.StudentId)
        {
            throw new UnauthorizedAccessException(
                "Players can only view their own summary.");
        }

        Player player = _playerReader.GetPlayer(requester.StudentId);

        EligibilityReportEntry? eligibility = _eligibilityService
            .GenerateEligibilityReport()
            .FirstOrDefault(entry => entry.StudentId == player.StudentId);

        WeeklyAcademicProgressReport? standing = _standingService
            .GetWeeklyAcademicProgressReport()
            .FirstOrDefault(report => report.StudentId == player.StudentId);

        return new PlayerSelfViewDto
        {
            StudentId                 = player.StudentId,
            Name                      = player.Name,
            PositionTitle             = player.Position?.Title,
            CoachName                 = player.Coach?.Name,
            JerseyNumber              = player.JerseyNumber,
            Status                    = player.Status,
            Grade                     = _gradeReader.GetGrade(player.StudentId),
            IsEligible                = player.EligibilityStatus,
            EligibilityCategory       = eligibility?.Status,
            RemainingEligibilityYears = eligibility?.RemainingYears,
            AcademicRiskLevel         = standing?.RiskLevel,
            AcademicFlags             = standing?.ActiveFlags ?? Array.Empty<string>(),
            UpcomingSessions          = GetUpcomingSessions(player.StudentId)
        };
    }

    private IReadOnlyList<UpcomingSessionDto> GetUpcomingSessions(int studentId)
    {
        DateTime now = DateTime.Now;

        return _sessionRepository.GetAll()
            .Where(session => session.ScheduledAt > now
                              && session.Players.Any(p => p.StudentId == studentId))
            .OrderBy(session => session.ScheduledAt)
            .Select(session => new UpcomingSessionDto(
                session.ScheduledAt,
                session.Coaches.Select(coach => coach.Name).ToList().AsReadOnly()))
            .ToList()
            .AsReadOnly();
    }
}
