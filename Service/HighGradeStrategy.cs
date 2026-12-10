namespace ITCS_3112_Project.Service;

using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

/// <summary>Concrete strategy: the highest score in the history.</summary>
public sealed class HighGradeStrategy : IGradeStatisticStrategy
{
    public string Name => "High";

    public double Calculate(IReadOnlyList<GradeEntry> history)
    {
        GradeHistoryGuard.RequireNonEmpty(history);
        return history.Max(entry => entry.Grade.Score);
    }
}
