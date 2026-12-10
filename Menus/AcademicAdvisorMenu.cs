namespace ITCS_3112_Project.Menus;

using System;
using ITCS_3112_Project.Auth;
using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;

public class AcademicAdvisorMenu : IStaffMenu
{
    private readonly AuthenticatedUserDto _user;
    private readonly IPlayerEligibilityService? _eligibilityService;
    private readonly IAcademicStandingService? _standingService;

    public AcademicAdvisorMenu(
        AuthenticatedUserDto user,
        IPlayerEligibilityService? eligibilityService = null,
        IAcademicStandingService? standingService = null)
    {
        _user = user;
        _eligibilityService = eligibilityService;
        _standingService = standingService;
    }

    public void DisplayMenu()
    {
        Console.WriteLine($"\n=== Academic Advisor Dashboard — Welcome, {_user.DisplayName} ===");
        Console.WriteLine("  [1] Log / Update Player Eligibility & Benchmarks");
        Console.WriteLine("  [2] View Player Eligibility Report");
        Console.WriteLine("  [3] Log Player GPA & Credit Thresholds");
        Console.WriteLine("  [4] Generate Weekly Academic Progress & Early-Warning Report");
        Console.WriteLine("  [0] Log Out");
    }

    public void HandleSelection(string choice)
    {
        if (_eligibilityService == null || _standingService == null)
        {
            Console.WriteLine("Academic services are not initialized.");
            return;
        }

        switch (choice)
        {
            case "1":
                Console.Write("Enter Student ID: ");
                int eligId = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("College Years Completed: ");
                int years = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Redshirt Status (true/false): ");
                bool redshirt = bool.Parse(Console.ReadLine() ?? "false");
                Console.Write("Remaining Eligibility Years: ");
                int remaining = int.Parse(Console.ReadLine() ?? "4");
                Console.Write("Total Credits Completed: ");
                int credits = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Games Played This Season: ");
                int games = int.Parse(Console.ReadLine() ?? "0");

                _eligibilityService.LogPlayerEligibility(eligId, years, redshirt, remaining);
                _eligibilityService.EvaluateBenchmarks(eligId, credits, games);
                Console.WriteLine("Eligibility logged and evaluated.");
                break;

            case "2":
                Console.WriteLine("\n--- PLAYER ELIGIBILITY REPORT ---");
                foreach (EligibilityReportEntry entry in _eligibilityService.GenerateEligibilityReport())
                {
                    Console.WriteLine(
                        $"[{entry.Status}] {entry.PlayerName} (ID {entry.StudentId}) | " +
                        $"Years: {entry.CollegeYearsCompleted}, Redshirt: {entry.IsRedshirt}, " +
                        $"Remaining: {entry.RemainingYears} | {entry.Notes}");
                }
                break;

            case "3":
                Console.Write("Enter Student ID: ");
                int gpaId = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Current GPA (0.0 - 4.0): ");
                double gpa = double.Parse(Console.ReadLine() ?? "0.0");
                Console.Write("Current Term Enrolled Credits: ");
                int termCredits = int.Parse(Console.ReadLine() ?? "0");

                _standingService.LogAcademicStanding(gpaId, gpa, termCredits);
                Console.WriteLine("Academic standing logged.");
                break;

            case "4":
                Console.WriteLine("\n--- WEEKLY ACADEMIC PROGRESS & EARLY-WARNING REPORT ---");
                foreach (WeeklyAcademicProgressReport r in _standingService.GetWeeklyAcademicProgressReport())
                {
                    Console.WriteLine($"[{r.RiskLevel}] {r.PlayerName} (ID {r.StudentId}) | GPA: {r.Gpa:F2} | Credits: {r.EnrolledCredits}");
                    foreach (string flag in r.ActiveFlags)
                    {
                        Console.WriteLine($"   -> {flag}");
                    }
                }
                break;
        }
    }
}