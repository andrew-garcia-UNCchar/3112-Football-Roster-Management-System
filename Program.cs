using System.Collections.Generic;
using System.Linq;
using System;
using ITCS_3112_Project.Auth;
using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;
using ITCS_3112_Project.Service;

namespace ITCS_3112_Project;

class Program
{
    static void Main(string[] args)
    {
        // ── MEMO 3-2: Factory Method Pattern (Creational) ──────────────────────
        // Use case: Log in as staff and start a role-based session.
        //
        // The seed accounts below stand in for a real credential store.
        // After authentication succeeds, LoginController dispatches to the
        // correct StaffMenuFactory subclass — no switch statement required.
        // Each factory's CreateMenu() override returns the appropriate IStaffMenu.
        var accounts = new Dictionary<string, StaffAccount>(StringComparer.OrdinalIgnoreCase)
        {
            ["talbin"] = new StaffAccount("talbin", "coach123", StaffRole.HeadCoach, "Tim Albin"),
            ["preynolds"] = new StaffAccount("preynolds", "assist456", StaffRole.PositionCoach, "Pat Reynolds"),
            ["jadvisor"] = new StaffAccount("jadvisor", "advise789", StaffRole.AcademicAdvisor, "Jane Advisor")
        };

        var loginController = new LoginController(accounts);
        loginController.Login();

        Console.WriteLine();
        Console.WriteLine("── Continuing with existing roster-management demo ──────────────────");
        Console.WriteLine();
        // ── END MEMO 3-2 login block ────────────────────────────────────────────

        IPlayerService playerService = new PlayerRepository();
        ITrainingSessionRepository trainingSessionRepository = new TrainingSessionRepository();

        Console.WriteLine("Setup: Coaches and Positions");
        var quarterbackPosition = new Position("Quarterback");
        var headCoach = new Coach(1, "Tim Albin", "talbin@uncc.edu", "7045551234");
        headCoach.SetPosition(quarterbackPosition);
        quarterbackPosition.SetCoach(headCoach);
        Console.WriteLine($"Created Coach {headCoach.Name} responsible for {quarterbackPosition.Title}.");

        var runningBackPosition = new Position("Running Back");
        var assistantCoach = new Coach(2, "Pat Reynolds", "preynolds@uncc.edu", "7045555678");
        assistantCoach.SetPosition(runningBackPosition);
        runningBackPosition.SetCoach(assistantCoach);
        Console.WriteLine($"Created Coach {assistantCoach.Name} responsible for {runningBackPosition.Title}.");

        IReadOnlyList<Coach> trainingCoaches = new List<Coach>
        {
            headCoach,
            assistantCoach
        }.AsReadOnly();

        ITrainingScheduling trainingScheduling =
            new TrainingSchedulingService(playerService, trainingSessionRepository, trainingCoaches);

        ITrainingRescheduling trainingRescheduling = new TrainingReschedulingService(trainingSessionRepository);

        ICoachAvailability coachAvailability = new CoachAvailibilityService(trainingCoaches);

        ITrainingAvailability trainingAvailability = new TrainingAvailabilityService(trainingCoaches);

        ITrainingSessionFacade trainingFacade = new TrainingSessionFacade(trainingScheduling, trainingRescheduling,
            coachAvailability, trainingAvailability);

        Console.WriteLine();
        Console.WriteLine("CREATE: Adding Players");
        var player1 = new Player(800235253, "Jordan Smith", "jsmith@uncc.edu", "7045550001", true);
        player1.SetPosition(quarterbackPosition);
        player1.SetCoach(headCoach);
        quarterbackPosition.AddPlayer(player1);
        playerService.AddPlayer(player1);
        Console.WriteLine(
            $"Added Player {player1.Name} (ID {player1.StudentId}) - {player1.Position?.Title}, Coach: {player1.Coach?.Name}");

        var player2 = new Player(800252641, "Casey Nguyen", "cnguyen@uncc.edu", "7045550002", true);
        player2.SetPosition(runningBackPosition);
        player2.SetCoach(assistantCoach);
        runningBackPosition.AddPlayer(player2);
        playerService.AddPlayer(player2);
        Console.WriteLine(
            $"Added Player {player2.Name} (ID {player2.StudentId}) - {player2.Position?.Title}, Coach: {player2.Coach?.Name}");

        // playerService.AddPlayer(player2);
        // Console.WriteLine($"Added Player {player2.Name} (ID {player2.StudentId}) - {player2.Position?.Title}, Coach: {player2.Coach?.Name}");

        Console.WriteLine("\nESTABLISH COACH AVAILABILITY");

        DateTime trainingDay = DateTime.Today.AddDays(1);
        DateTime nextTrainingDay = trainingDay.AddDays(1);

        CoachAvailability headAvailability =
            trainingFacade.EstablishAvailability(
                headCoach.CoachId,
                trainingDay.AddHours(10),
                trainingDay.AddHours(14));

        CoachAvailability assistantAvailability =
            trainingFacade.EstablishAvailability(
                assistantCoach.CoachId,
                trainingDay.AddHours(12),
                trainingDay.AddHours(16));

        Console.WriteLine(
            $"{headCoach.Name}: {headAvailability.Start:g} - " +
            $"{headAvailability.End:t}");

        Console.WriteLine(
            $"{assistantCoach.Name}: {assistantAvailability.Start:g} - " +
            $"{assistantAvailability.End:t}");

        trainingFacade.EstablishAvailability(
            headCoach.CoachId,
            nextTrainingDay.AddHours(9),
            nextTrainingDay.AddHours(12));

        trainingFacade.EstablishAvailability(
            assistantCoach.CoachId,
            nextTrainingDay.AddHours(10),
            nextTrainingDay.AddHours(13));

        Console.WriteLine("\nFIND MUTUALLY AVAILABLE TRAINING TIMES");

        List<int> selectedCoachIds = new()
        {
            headCoach.CoachId,
            assistantCoach.CoachId
        };

        IReadOnlyList<CoachAvailability> availableTimes =
            trainingFacade.FindAvailableTimes(
                selectedCoachIds, trainingDay);

        Console.WriteLine($"Requested date: {trainingDay:d}");
        Console.WriteLine($"Coaches: {headCoach.Name}, {assistantCoach.Name}");

        if (availableTimes.Count == 0)
        {
            Console.WriteLine("No mutually available training times found.");
        }
        else
        {
            foreach (CoachAvailability time in availableTimes)
            {
                Console.WriteLine(
                    $"Available: {time.Start:t} - {time.End:t}");
            }
        }

        Console.WriteLine("\nCREATE TRAINING SESSION");

        DateTime requestedTime = trainingDay.AddHours(13);
        Console.WriteLine($"Requested session time: {requestedTime:g}");

        TrainingSession scheduledSession = trainingFacade.ScheduleSession(
            new List<int> { headCoach.CoachId, assistantCoach.CoachId },
            new List<int> { player1.StudentId, player2.StudentId },
            requestedTime);

        Console.WriteLine($"Confirmed session: {scheduledSession.Id}");
        Console.WriteLine($"Scheduled time: {scheduledSession.ScheduledAt:g}");
        Console.WriteLine($"Coaches: {string.Join(", ", scheduledSession.Coaches.Select(coach => coach.Name))}");
        Console.WriteLine($"Players: {string.Join(", ", scheduledSession.Players.Select(player => player.Name))}");
        Console.WriteLine($"Created {trainingSessionRepository.GetAll().Count} training sessions.");

        Console.WriteLine();

        Console.WriteLine("RESCHEDULE TRAINING SESSION");

        Console.WriteLine($"Original time: {scheduledSession.ScheduledAt:g}");

        TrainingSession rescheduledSession = trainingFacade.RescheduleSession(
            scheduledSession.Id, headCoach.CoachId, nextTrainingDay.AddHours(11));

        Console.WriteLine($"Updated time: {rescheduledSession.ScheduledAt:g}");
        Console.WriteLine($"Stored time: {trainingSessionRepository.GetById(scheduledSession.Id).ScheduledAt:g}");

        Console.WriteLine();
        Console.WriteLine("READ: Retrieve One Player by StudentId");
        var retrievedPlayer = playerService.GetPlayer(800235253);
        Console.WriteLine($"Retrieved Player {retrievedPlayer.Name} (ID {retrievedPlayer.StudentId})");

        Console.WriteLine();
        Console.WriteLine("READ: Retrieve All Players");
        foreach (var player in playerService.GetAllPlayers())
        {
            Console.WriteLine(
                $"- {player.Name} (ID {player.StudentId}), Position: {player.Position?.Title}, Coach: {player.Coach?.Name}");
        }

        Console.WriteLine();
        Console.WriteLine("UPDATE: Move Player 800235253 to a New Position");
        Console.WriteLine($"Before update: {player1.Name} plays {player1.Position?.Title}");
        var wideReceiverPosition = new Position("Wide Receiver");
        wideReceiverPosition.SetCoach(headCoach);

        var updateTemplate = new Player(800235253, "placeholder", "placeholder@uncc.edu", "0000000000", true);
        updateTemplate.SetPosition(wideReceiverPosition);

        playerService.UpdatePlayer(800235253, updateTemplate);

        wideReceiverPosition.AddPlayer(player1);
        quarterbackPosition.RemovePlayer(player1);

        Console.WriteLine($"After update: {player1.Name} plays {player1.Position?.Title}");

        Console.WriteLine();
        Console.WriteLine("STATUS TRACKING: Update and Query Player Status");
        Console.WriteLine($"Initial status for {player1.Name}: {player1.Status}");
        playerService.UpdatePlayerStatus(player1.StudentId, PlayerStatus.Injured);
        Console.WriteLine($"Updated status for {player1.Name}: {player1.Status}");

        playerService.UpdatePlayerStatus(player2.StudentId, PlayerStatus.Recovering);
        Console.WriteLine($"Updated status for {player2.Name}: {player2.Status}");

        Console.WriteLine("\nPlayers filtered by status 'Injured':");
        foreach (var injuredPlayer in playerService.GetPlayersByStatus(PlayerStatus.Injured))
        {
            Console.WriteLine(
                $"- {injuredPlayer.Name} (ID {injuredPlayer.StudentId}): Status = {injuredPlayer.Status}");
        }

        Console.WriteLine();
        Console.WriteLine("DELETE: Remove Player 800252641");
        playerService.RemovePlayer(800252641);
        runningBackPosition.RemovePlayer(player2);
        Console.WriteLine("Remaining players after delete:");
        foreach (var player in playerService.GetAllPlayers())
        {
            Console.WriteLine($"- {player.Name} (ID {player.StudentId})");
        }

        Console.WriteLine();
        Console.WriteLine("REJECTED: Domain-Object Operation (Coach with empty name)");
        try
        {
            var invalidCoach = new Coach(3, "", "invalid@uncc.edu", "7045559999");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Rejected as expected: {ex.Message}");
        }

        Console.WriteLine($"Existing Coach {headCoach.Name} is unaffected and still valid.");

        Console.WriteLine();
        Console.WriteLine("REJECTED: Service Operation (Duplicate StudentId)");
        try
        {
            var duplicatePlayer = new Player(800235253, "Duplicate Player", "dup@uncc.edu", "7045550099", true);
            playerService.AddPlayer(duplicatePlayer);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Rejected as expected: {ex.Message}");
        }

        Console.WriteLine("Service collection remains valid:");
        foreach (var player in playerService.GetAllPlayers())
        {
            Console.WriteLine($"- {player.Name} (ID {player.StudentId})");
        }

        // TESTING PERFORMANCE GRADE
        IPerformanceGradeRepository gradeRepository = new PerformanceGradeRepository();

        IPerformanceGradeAssigner gradeAssigner =
            new PerformanceGradeService(playerService, gradeRepository);

        IPerformanceGradeReader gradeReader =
            (IPerformanceGradeReader)gradeAssigner;

        Console.WriteLine();
        Console.WriteLine("PERFORMANCE GRADE: Assign and Read");

        gradeAssigner.AssignGrade(player1.StudentId, new PerformanceGrade(95));

        PerformanceGrade? player1Grade = gradeReader.GetGrade(player1.StudentId);

        Console.WriteLine(
            $"{player1.Name}: Score = {player1Grade!.Score}, Letter = {player1Grade.Letter}");

        Console.WriteLine();
        Console.WriteLine("PERFORMANCE GRADE: Update");

        gradeAssigner.AssignGrade(player1.StudentId, new PerformanceGrade(78));

        player1Grade = gradeReader.GetGrade(player1.StudentId);

        Console.WriteLine(
            $"{player1.Name}: Updated Score = {player1Grade!.Score}, Letter = {player1Grade.Letter}");

        Console.WriteLine();
        Console.WriteLine("PERFORMANCE GRADE: Invalid Scores");

        try
        {
            _ = new PerformanceGrade(101);
            Console.WriteLine("ERROR: Score 101 should have been rejected.");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Rejected as expected: {ex.Message}");
        }

        try
        {
            _ = new PerformanceGrade(-1);
            Console.WriteLine("ERROR: Score -1 should have been rejected.");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Rejected as expected: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("PERFORMANCE GRADE: Deleted Player");

        try
        {
            gradeAssigner.AssignGrade(player2.StudentId, new PerformanceGrade(84));
            Console.WriteLine("ERROR: A grade was assigned to a deleted player.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Rejected as expected: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("PERFORMANCE GRADE: Nonexistent Player");

        try
        {
            gradeAssigner.AssignGrade(999999999, new PerformanceGrade(90));
            Console.WriteLine("ERROR: A grade was assigned to a nonexistent player.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Rejected as expected: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("PLAYER DASHBOARD: View All Players");

        // A player with no grade, so the dashboard can show "Not graded".
        var player3 = new Player(800300001, "Riley Brooks", "rbrooks@uncc.edu", "7045550003", true);
        player3.SetPosition(runningBackPosition);
        player3.SetCoach(assistantCoach);
        runningBackPosition.AddPlayer(player3);
        playerService.AddPlayer(player3);
        Console.WriteLine($"Added Player {player3.Name} (ID {player3.StudentId}) with no grade assigned.");

        // IPlayerService extends IPlayerReader, so playerService can be passed directly.
        IPlayerDashboardService dashboardService =
            new PlayerDashboardService(playerService, gradeReader);

        Console.WriteLine("Requested: dashboards for all players");

        foreach (PlayerDashboard dashboard in dashboardService.GetAllDashboards())
        {
            Console.WriteLine(
                $"- {dashboard.Name} (ID {dashboard.StudentId}) | Status: {dashboard.Status} | " +
                $"Grade: {dashboard.GradeText}");
            Console.WriteLine(
                $"  Position: {dashboard.PositionTitle ?? "Unassigned"} | " +
                $"Coach: {dashboard.CoachName ?? "Unassigned"} | " +
                $"Eligible: {dashboard.EligibilityStatus}");
            Console.WriteLine(
                $"  Email: {dashboard.UniversityEmail} | Phone: {dashboard.PhoneNumber}");
        }

        // TESTING JERSEY NUMBER ASSIGNMENT (SINGLETON PATTERN)
        Console.WriteLine();
        Console.WriteLine("JERSEY NUMBER ASSIGNMENT: Singleton Pattern");

        var jerseyManager = JerseyAssignmentManager.Instance;
        string currentSeason = "2026";

        // Register active players with the Singleton manager
        jerseyManager.RegisterPlayer(player1);
        jerseyManager.RegisterPlayer(player3);

        // 1. View available numbers for Jordan Smith (Wide Receiver)
        var availableForPlayer1 = jerseyManager.GetAvailableNumbers(player1, currentSeason);
        Console.WriteLine(
            $"Available numbers for {player1.Name} ({player1.Position?.Title}): {string.Join(", ", availableForPlayer1.Take(10))}...");

        // 2. Assign a valid jersey number to Jordan Smith
        var assignResult1 = jerseyManager.AssignJerseyNumber(player1.StudentId, 11, currentSeason);
        if (assignResult1.IsSuccess)
        {
            Console.WriteLine($"SUCCESS: Assigned #{player1.JerseyNumber} to {player1.Name} (ID {player1.StudentId}).");
        }
        else
        {
            Console.WriteLine($"FAILURE: {assignResult1.ErrorMessage}");
        }

        // 3. Reject duplicate jersey number assignment in the same season
        var duplicateResult = jerseyManager.AssignJerseyNumber(player3.StudentId, 11, currentSeason);
        if (!duplicateResult.IsSuccess)
        {
            Console.WriteLine($"Rejected duplicate number as expected: {duplicateResult.ErrorMessage}");
        }

        // 4. Assign a valid jersey number to Riley Brooks (Running Back)
        var assignResult3 = jerseyManager.AssignJerseyNumber(player3.StudentId, 24, currentSeason);
        if (assignResult3.IsSuccess)
        {
            Console.WriteLine($"SUCCESS: Assigned #{player3.JerseyNumber} to {player3.Name} (ID {player3.StudentId}).");
        }

        // 5. Verify Singleton reference equality across calls
        var sameManagerReference = JerseyAssignmentManager.Instance;
        Console.WriteLine($"Singleton instance verified: {ReferenceEquals(jerseyManager, sameManagerReference)}");

        // ===== USE CASE: View a player's grade history and performance stats =====
        Console.WriteLine();
        Console.WriteLine("GRADE HISTORY: View History and Performance Stats");

        void PrintReport(IPlayerPerformanceReportService reportSvc, Coach? requester, int id)
        {
            try
            {
                PlayerPerformanceReport report = reportSvc.GetReport(requester!, id);
                Console.WriteLine($"{report.PlayerName} (ID {report.StudentId})");

                if (!report.HasGrades)
                {
                    Console.WriteLine("  No grade");
                    return;
                }

                foreach (GradeEntry entry in report.History)
                {
                    Console.WriteLine($"  {entry.RecordedAt:g}: {entry.Grade.Score} ({entry.Grade.Letter})");
                }

                foreach (GradeStatistic statistic in report.Statistics)
                {
                    Console.WriteLine($"  {statistic.Name}: {statistic.Value}");
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Rejected as expected: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Rejected as expected: {ex.Message}");
            }
        }

        //Testing for the performance history 
        var reportGradeRepository = new PerformanceGradeRepository();
        var reportGradeAssigner = new PerformanceGradeService(playerService, reportGradeRepository);

        var statisticStrategies = new List<IGradeStatisticStrategy>
        {
            new LowGradeStrategy(),
            new HighGradeStrategy(),
            new AverageGradeStrategy(),
            new CurrentGradeStrategy()
        };

        IPlayerPerformanceReportService reportService =
            new PlayerPerformanceReportService(playerService, reportGradeRepository, statisticStrategies);

        reportGradeAssigner.AssignGrade(player1.StudentId, new PerformanceGrade(95));
        reportGradeAssigner.AssignGrade(player1.StudentId, new PerformanceGrade(78));
        reportGradeAssigner.AssignGrade(player1.StudentId, new PerformanceGrade(88));
        reportGradeAssigner.AssignGrade(player1.StudentId, new PerformanceGrade(91));

        Console.WriteLine("\nTEST 1: Coach views a graded player");
        PrintReport(reportService, headCoach, player1.StudentId);

        Console.WriteLine("\nTEST 2: Coach views a player with no grades");
        PrintReport(reportService, headCoach, player3.StudentId);

        Console.WriteLine("\nTEST 3: Requester is not a coach");
        PrintReport(reportService, null, player1.StudentId);

        Console.WriteLine("\nTEST 4: Student ID is not positive");
        PrintReport(reportService, headCoach, 0);

        Console.WriteLine("\nTEST 5: Deleted player");
        PrintReport(reportService, headCoach, player2.StudentId);

        Console.WriteLine("\nTEST 6: Nonexistent player");
        PrintReport(reportService, headCoach, 999999999);

        // ===== QUICK TEST: position summary and player comparison =====
        Console.WriteLine();
        Console.WriteLine("QUICK TEST: Summary and Comparison");

        var player4 = new Player(800400001, "Marcus Hill", "mhill@uncc.edu", "7045550004", true);
        player4.SetPosition(wideReceiverPosition);
        player4.SetCoach(headCoach);
        wideReceiverPosition.AddPlayer(player4);
        playerService.AddPlayer(player4);
        reportGradeAssigner.AssignGrade(player4.StudentId, new PerformanceGrade(70));
        reportGradeAssigner.AssignGrade(player4.StudentId, new PerformanceGrade(85));

        var summaryService = new PositionPerformanceSummaryService(playerService, reportGradeRepository);
        var comparisonService = new PlayerComparisonService(playerService, reportGradeRepository);

        PositionPerformanceSummary summary = summaryService.GetSummary(headCoach, wideReceiverPosition);
        Console.WriteLine($"{summary.PositionTitle}: {summary.PlayerCount} players, graded {summary.GradedCount}");
        Console.WriteLine(
            $"Average {summary.AverageGrade}, Highest {summary.HighestGrade}, Lowest {summary.LowestGrade}");
        Console.WriteLine($"Ungraded: {summary.UngradedCount}");
        foreach (var statusCount in summary.StatusCounts)
        {
            Console.WriteLine($"  {statusCount.Key}: {statusCount.Value}");
        }

        PlayerComparison comparison = comparisonService.Compare(headCoach, player1.StudentId, player4.StudentId);
        Console.WriteLine(
            $"{comparison.FirstName}: grade {comparison.FirstGrade}, {comparison.FirstTrend}, {comparison.FirstStatus}");
        Console.WriteLine(
            $"{comparison.SecondName}: grade {comparison.SecondGrade}, {comparison.SecondTrend}, {comparison.SecondStatus}");
        Console.WriteLine(
            $"Leaders - Grade: {comparison.GradeLeader ?? "none"}, Trend: {comparison.TrendLeader ?? "none"}, Availability: {comparison.AvailabilityLeader ?? "none"}");

        try
        {
            comparisonService.Compare(headCoach, player1.StudentId, player3.StudentId);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Rejected as expected: {ex.Message}");
        }
        
        // ===== USE CASES: Track Player Eligibility & Academic Standing =====
        Console.WriteLine();
        Console.WriteLine("ACADEMIC ADVISING: Player Eligibility & Academic Standing");

        IAcademicRecordRepository academicRepo = new AcademicRecordRepository();
        IPlayerEligibilityService eligibilityService = new PlayerEligibilityService(academicRepo, playerService);
        IAcademicStandingService academicStandingService = new AcademicStandingService(academicRepo, playerService);

        // 1. Academic Advisor logs college years, redshirt status, and remaining eligibility
        eligibilityService.LogPlayerEligibility(player1.StudentId, collegeYears: 3, isRedshirt: false, remainingYears: 1);
        eligibilityService.EvaluateBenchmarks(player1.StudentId, creditsCompleted: 72, gamesPlayed: 6); // Exceeds 4-game cap -> burns final year

        eligibilityService.LogPlayerEligibility(player3.StudentId, collegeYears: 1, isRedshirt: false, remainingYears: 4);
        eligibilityService.EvaluateBenchmarks(player3.StudentId, creditsCompleted: 18, gamesPlayed: 2); // Missed 24-credit benchmark + <=4 games -> PendingFlag

        eligibilityService.LogPlayerEligibility(player4.StudentId, collegeYears: 2, isRedshirt: true, remainingYears: 2);
        eligibilityService.EvaluateBenchmarks(player4.StudentId, creditsCompleted: 54, gamesPlayed: 8); // Exceeds cap -> 1 year left (ApproachingExhaustion)

        Console.WriteLine("\n--- Eligibility Report ---");
        foreach (EligibilityReportEntry entry in eligibilityService.GenerateEligibilityReport())
        {
            Console.WriteLine(
                $"[{entry.Status}] {entry.PlayerName} (ID {entry.StudentId}) | " +
                $"Years: {entry.CollegeYearsCompleted}, Redshirt: {entry.IsRedshirt}, " +
                $"Remaining: {entry.RemainingYears} | {entry.Notes}");
        }

        // 2. Academic Advisor logs GPA and credit loads
        academicStandingService.LogAcademicStanding(player1.StudentId, gpa: 3.25, currentTermCredits: 15); // GoodStanding
        academicStandingService.LogAcademicStanding(player3.StudentId, gpa: 1.85, currentTermCredits: 12); // AtRisk (GPA < 2.0)
        academicStandingService.LogAcademicStanding(player4.StudentId, gpa: 2.15, currentTermCredits: 9);  // AtRisk (Credits < 12 + GPA warning)

        // 3. Coaches / Staff view read-only Weekly Academic Progress Report & Early-Warning Flags
        Console.WriteLine("\n--- Weekly Academic Progress Report (Read-Only for Coaches & Staff) ---");
        foreach (WeeklyAcademicProgressReport progress in academicStandingService.GetWeeklyAcademicProgressReport())
        {
            Console.WriteLine(
                $"[{progress.RiskLevel}] {progress.PlayerName} (ID {progress.StudentId}) | " +
                $"GPA: {progress.Gpa:F2} | Credits: {progress.EnrolledCredits}");

            foreach (string flag in progress.ActiveFlags)
            {
                Console.WriteLine($"   -> {flag}");
            }
        }

        // ===== USE CASE: View my personal player summary =====
        Console.WriteLine();
        Console.WriteLine("PLAYER SELF-SUMMARY: Player views their own data");

        // A second upcoming session so the summary and roster show more than one session.
        trainingFacade.ScheduleSession(
            new List<int> { headCoach.CoachId },
            new List<int> { player1.StudentId, player3.StudentId, player4.StudentId },
            trainingDay.AddHours(11));

        var playerAccounts = new Dictionary<string, PlayerAccount>(StringComparer.OrdinalIgnoreCase)
        {
            ["jsmith"] = new PlayerAccount("jsmith", "player123", player1.StudentId, player1.Name),
            ["rbrooks"] = new PlayerAccount("rbrooks", "player456", player3.StudentId, player3.Name)
        };

        var playerLogin = new PlayerLoginController(playerAccounts);

        IPlayerSelfViewService selfViewService = new PlayerSelfViewService(
            playerService, reportGradeAssigner, eligibilityService, academicStandingService, trainingSessionRepository);

        void PrintSelfView(AuthenticatedPlayerDto me, int requestedId)
        {
            try
            {
                PlayerSelfViewDto view = selfViewService.GetMySummary(me, requestedId);
                Console.WriteLine($"{view.Name} (ID {view.StudentId})");
                Console.WriteLine(
                    $"  Position: {view.PositionTitle ?? "Unassigned"} | Coach: {view.CoachName ?? "Unassigned"} | " +
                    $"Jersey: {(view.JerseyNumber is null ? "None" : "#" + view.JerseyNumber)}");
                Console.WriteLine($"  Status: {view.Status} | Grade: {view.GradeText}");
                Console.WriteLine(
                    $"  Eligible: {(view.IsEligible ? "Yes" : "No")} | " +
                    $"Category: {view.EligibilityCategory?.ToString() ?? "Not recorded"} | " +
                    $"Remaining years: {view.RemainingEligibilityYears?.ToString() ?? "Not recorded"}");
                Console.WriteLine($"  Academic standing: {view.AcademicRiskLevel?.ToString() ?? "Not recorded"}");
                foreach (string flag in view.AcademicFlags)
                {
                    Console.WriteLine($"   -> {flag}");
                }

                Console.WriteLine($"  Upcoming training sessions: {view.UpcomingSessions.Count}");
                foreach (UpcomingSessionDto session in view.UpcomingSessions)
                {
                    Console.WriteLine($"   - {session.ScheduledAt:g} with {string.Join(", ", session.CoachNames)}");
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Denied as expected: {ex.Message}");
            }
        }

        Console.WriteLine("\nTEST 1: Jordan Smith logs in and views their own summary");
        AuthenticatedPlayerDto? jordan = playerLogin.Login("jsmith", "player123");
        if (jordan is null)
        {
            Console.WriteLine("ERROR: Valid player login was rejected.");
        }
        else
        {
            Console.WriteLine($"Login successful. Welcome, {jordan.DisplayName}.");
            PrintSelfView(jordan, jordan.StudentId);

            Console.WriteLine($"\nTEST 2: Jordan Smith requests Riley Brooks's summary (ID {player3.StudentId})");
            PrintSelfView(jordan, player3.StudentId);
        }

        Console.WriteLine("\nTEST 3: Player login with the wrong password");
        AuthenticatedPlayerDto? badLogin = playerLogin.Login("rbrooks", "wrongpass");
        Console.WriteLine(badLogin is null
            ? "Rejected as expected: invalid credentials."
            : "ERROR: Invalid credentials were accepted.");

        // ===== USE CASE: Export a roster report =====
        Console.WriteLine();
        Console.WriteLine("ROSTER REPORT: Head coach exports the roster to CSV");

        IPlayerDashboardService rosterDashboardService =
            new PlayerDashboardService(playerService, reportGradeAssigner);

        IRosterReportService rosterReportService = new RosterReportService(
            rosterDashboardService, eligibilityService, trainingSessionRepository, new CsvRosterReportExporter());

        Console.WriteLine("\nTEST 1: Head coach exports the roster");
        var headCoachUser = new AuthenticatedUserDto(accounts["talbin"]);
        RosterExportResult export = rosterReportService.ExportRoster(headCoachUser, "Reports");
        Console.WriteLine("Roster report exported.");
        Console.WriteLine($"  File: {export.FilePath}");
        Console.WriteLine($"  Players included: {export.PlayerCount}");
        Console.WriteLine($"  Generated: {export.GeneratedAt:g}");

        Console.WriteLine("\nTEST 2: Position coach tries to export the roster");
        try
        {
            var positionCoachUser = new AuthenticatedUserDto(accounts["preynolds"]);
            rosterReportService.ExportRoster(positionCoachUser, "Reports");
            Console.WriteLine("ERROR: A position coach was allowed to export.");
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine($"Denied as expected: {ex.Message}");
        }
    }
}