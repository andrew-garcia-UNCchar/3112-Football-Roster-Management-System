namespace ITCS_3112_Project.Service;

using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

/// <summary>Concrete strategy: the lowest score in the history.</summary>
public sealed class LowGradeStrategy : IGradeStatisticStrategy
{
    public string Name => "Low";

    public double Calculate(IReadOnlyList<GradeEntry> history)
    {
        GradeHistoryGuard.RequireNonEmpty(history);
        return history.Min(entry => entry.Grade.Score);
    }
}
