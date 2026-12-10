namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;
using ITCS_3112_Project.Rules;

/// <summary>
/// Singleton Manager that coordinates jersey assignments across the application.
/// Ensures centralized state, thread safety, and unified rule validation.
/// </summary>
public sealed class JerseyAssignmentManager
{
    // Lazy<T> guarantees thread-safe, lazy initialization without explicit locks
    private static readonly Lazy<JerseyAssignmentManager> _instance =
        new Lazy<JerseyAssignmentManager>(() => new JerseyAssignmentManager());

    // In-memory data store owned by the Singleton
    private readonly Dictionary<int, Player> _players = new();
    private readonly HashSet<string> _assignedJerseyKeys = new(); // Key: "Season-JerseyNumber"
    private readonly List<IPlayerNumberRule> _rules = new();
    private readonly object _assignmentLock = new();

    /// <summary>
    /// Gets the global instance of the JerseyAssignmentManager.
    /// </summary>
    public static JerseyAssignmentManager Instance => _instance.Value;

    // Private constructor prevents external instantiation
    private JerseyAssignmentManager()
    {
        RegisterRule(new PositionalNumberRule());
    }

    /// <summary>
    /// Registers a validation rule into the system engine.
    /// </summary>
    public void RegisterRule(IPlayerNumberRule rule)
    {
        if (rule != null && !_rules.Contains(rule))
        {
            _rules.Add(rule);
        }
    }

    /// <summary>
    /// Registers a player into the managed repository.
    /// </summary>
    public void RegisterPlayer(Player player)
    {
        if (player == null) throw new ArgumentNullException(nameof(player));

        lock (_assignmentLock)
        {
            _players[player.StudentId] = player;
        }
    }

    /// <summary>
    /// Retrieves a player by Student ID.
    /// </summary>
    public Player? GetPlayer(int studentId)
    {
        lock (_assignmentLock)
        {
            _players.TryGetValue(studentId, out var player);
            return player;
        }
    }

    /// <summary>
    /// Calculates all available jersey numbers for a player based on current assignments and positional rules.
    /// </summary>
    public IEnumerable<int> GetAvailableNumbers(Player player, string season)
    {
        var available = new List<int>();

        lock (_assignmentLock)
        {
            for (int number = 1; number <= 99; number++)
            {
                string key = $"{season}-{number}";

                // 1. Must not already be assigned in this season
                if (_assignedJerseyKeys.Contains(key))
                    continue;

                // 2. Must satisfy all positional validation rules
                bool isValid = _rules.All(r => r.Validate(player, number).IsSuccess);
                if (isValid)
                {
                    available.Add(number);
                }
            }
        }

        return available;
    }

    /// <summary>
    /// Thread-safe assignment of a jersey number to a player.
    /// </summary>
    public RuleResult AssignJerseyNumber(int studentId, int requestedNumber, string season)
    {
        lock (_assignmentLock)
        {
            if (!_players.TryGetValue(studentId, out var player))
            {
                return RuleResult.Failure($"Player with Student ID {studentId} was not found.");
            }

            if (!player.EligibilityStatus)
            {
                return RuleResult.Failure($"Player {player.Name} is currently ineligible.");
            }

            // Execute registered validation rules
            foreach (var rule in _rules)
            {
                var ruleResult = rule.Validate(player, requestedNumber);
                if (!ruleResult.IsSuccess)
                {
                    return ruleResult;
                }
            }

            // Check if jersey is already taken in the given season
            string targetKey = $"{season}-{requestedNumber}";
            if (_assignedJerseyKeys.Contains(targetKey))
            {
                return RuleResult.Failure($"Jersey #{requestedNumber} is already assigned to another player for season {season}.");
            }

            // Release previous number if reassigning
            if (player.JerseyNumber.HasValue)
            {
                string oldKey = $"{season}-{player.JerseyNumber.Value}";
                _assignedJerseyKeys.Remove(oldKey);
            }

            // Apply new assignment
            _assignedJerseyKeys.Add(targetKey);
            player.SetJerseyNumber(requestedNumber);

            return RuleResult.Success();
        }
    }
}