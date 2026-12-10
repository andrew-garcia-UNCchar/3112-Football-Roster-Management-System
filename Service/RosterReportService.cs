namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using ITCS_3112_Project.Auth;
using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;

// Use case: Export a roster report.
// Combines each player's dashboard data with eligibility and upcoming session
// counts into a RosterReport, then hands it to an IRosterReportExporter to write.
// Building the report and writing the file are kept apart, so a different
// file format only needs a new exporter.
public sealed class RosterReportService : IRosterReportService
{
    private readonly IPlayerDashboardService _dashboardService;
    private readonly IPlayerEligibilityService _eligibilityService;
    private readonly ITrainingSessionRepository _sessionRepository;
    private readonly IRosterReportExporter _exporter;

    public RosterReportService(
        IPlayerDashboardService dashboardService,
        IPlayerEligibilityService eligibilityService,
        ITrainingSessionRepository sessionRepository,
        IRosterReportExporter exporter)
    {
        _dashboardService   = dashboardService ?? throw new ArgumentNullException(nameof(dashboardService));
        _eligibilityService = eligibilityService ?? throw new ArgumentNullException(nameof(eligibilityService));
        _sessionRepository  = sessionRepository ?? throw new ArgumentNullException(nameof(sessionRepository));
        _exporter           = exporter ?? throw new ArgumentNullException(nameof(exporter));
    }

    public RosterReport BuildReport(AuthenticatedUserDto requester)
    {
        EnsureHeadCoach(requester);

        DateTime now = DateTime.Now;

        Dictionary<int, EligibilityReportEntry> eligibilityById = _eligibilityService
            .GenerateEligibilityReport()
            .ToDictionary(entry => entry.StudentId);

        List<TrainingSession> upcomingSessions = _sessionRepository.GetAll()
            .Where(session => session.ScheduledAt > now)
            .ToList();

        List<RosterReportRow> rows = new();

        foreach (PlayerDashboard dashboard in _dashboardService.GetAllDashboards())
        {
            eligibilityById.TryGetValue(dashboard.StudentId, out EligibilityReportEntry? eligibility);

            rows.Add(new RosterReportRow
            {
                StudentId                 = dashboard.StudentId,
                Name                      = dashboard.Name,
                PositionTitle             = dashboard.PositionTitle,
                CoachName                 = dashboard.CoachName,
                Status                    = dashboard.Status,
                Grade                     = dashboard.Grade,
                IsEligible                = dashboard.EligibilityStatus,
                EligibilityCategory       = eligibility?.Status,
                RemainingEligibilityYears = eligibility?.RemainingYears,
                UpcomingSessionCount      = upcomingSessions.Count(session =>
                    session.Players.Any(p => p.StudentId == dashboard.StudentId))
            });
        }

        return new RosterReport(now, rows.AsReadOnly());
    }

    public RosterExportResult ExportRoster(AuthenticatedUserDto requester, string outputDirectory)
    {
        RosterReport report = BuildReport(requester);
        string filePath = _exporter.Export(report, outputDirectory);

        return new RosterExportResult(filePath, report.Rows.Count, report.GeneratedAt);
    }

    private static void EnsureHeadCoach(AuthenticatedUserDto requester)
    {
        ArgumentNullException.ThrowIfNull(requester);

        if (requester.Role != StaffRole.HeadCoach)
        {
            throw new UnauthorizedAccessException(
                "Only the head coach can export the roster report.");
        }
    }
}
