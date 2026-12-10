namespace ITCS_3112_Project.Contracts;

using ITCS_3112_Project.Auth;
using ITCS_3112_Project.Domain;

public interface IRosterReportService
{
    // Builds the roster report. Head Coach only.
    RosterReport BuildReport(AuthenticatedUserDto requester);

    // Builds the report and writes it to the given directory. Head Coach only.
    RosterExportResult ExportRoster(AuthenticatedUserDto requester, string outputDirectory);
}
