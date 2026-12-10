namespace ITCS_3112_Project.Contracts;

using ITCS_3112_Project.Domain;

public interface IRosterReportExporter
{
    // Writes the report to a file in outputDirectory and returns the full file path.
    string Export(RosterReport report, string outputDirectory);
}
