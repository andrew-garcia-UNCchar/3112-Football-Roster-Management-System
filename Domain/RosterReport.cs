namespace ITCS_3112_Project.Domain;

using System;
using System.Collections.Generic;

// A point-in-time snapshot of the whole roster.
public sealed class RosterReport
{
    public DateTime GeneratedAt { get; }
    public IReadOnlyList<RosterReportRow> Rows { get; }

    public RosterReport(DateTime generatedAt, IReadOnlyList<RosterReportRow> rows)
    {
        GeneratedAt = generatedAt;
        Rows        = rows ?? throw new ArgumentNullException(nameof(rows));
    }
}
