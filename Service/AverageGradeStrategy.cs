namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

/// <summary>Concrete strategy: the mean score, rounded to one decimal place.</summary>
public sealed class AverageGradeStrategy : IGradeStatisticStrategy
{
    public string Name => "Average";

    public double Calculate(IReadOnlyList<GradeEntry> history)
    {
        GradeHistoryGuard.RequireNonEmpty(history);
        return Math.Round(history.Average(entry => entry.Grade.Score), 1);
    }
}
