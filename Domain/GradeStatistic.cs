namespace ITCS_3112_Project.Domain;

using System;

/// <summary>
/// Immutable result of one statistic calculation, such as "Average" = 88.
/// </summary>
public sealed class GradeStatistic
{
    public string Name { get; }
    public double Value { get; }

    /// <exception cref="ArgumentException">Thrown when name is empty.</exception>
    public GradeStatistic(string name, double value)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Statistic name cannot be empty.", nameof(name));
        }

        Name = name;
        Value = value;
    }
}
