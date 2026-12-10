namespace ITCS_3112_Project.Service;

using System.Collections.Generic;
using Contracts;
using Domain;

/// <summary>Concrete strategy: the most recently recorded score (last entry, since history is oldest first).</summary>
public sealed class CurrentGradeStrategy : IGradeStatisticStrategy
{
    public string Name => "Current";

    public double Calculate(IReadOnlyList<GradeEntry> history)
    {
        GradeHistoryGuard.RequireNonEmpty(history);
        return history[history.Count - 1].Grade.Score;
    }
}
