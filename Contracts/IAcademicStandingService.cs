namespace ITCS_3112_Project.Contracts;

using System.Collections.Generic;
using ITCS_3112_Project.Domain;

public interface IAcademicStandingService
{
    // Academic Advisor write operation
    void LogAcademicStanding(int studentId, double gpa, int currentTermCredits);

    // Read-only reports for Coaches, Staff, and Advisors
    IReadOnlyList<WeeklyAcademicProgressReport> GetWeeklyAcademicProgressReport();
    IReadOnlyList<WeeklyAcademicProgressReport> GetEarlyWarningReports();
}