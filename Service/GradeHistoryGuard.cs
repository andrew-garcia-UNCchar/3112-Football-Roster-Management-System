namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using Domain;

/// <summary>
/// Shared precondition check for the grade statistic strategies.
/// </summary>
internal static class GradeHistoryGuard
{
    internal static void RequireNonEmpty(IReadOnlyList<GradeEntry> history)
    {
        ArgumentNullException.ThrowIfNull(history);

        if (history.Count == 0)
        {
            throw new ArgumentException("At least one grade is required.", nameof(history));
        }
    }
}
