namespace ITCS_3112_Project.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using Contracts;
using Domain;

public class TrainingSessionRepository : ITrainingSessionRepository
{
    private readonly List<TrainingSession> _sessions = new();

    /// <inheritdoc />
    public void Add(TrainingSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        if (_sessions.Any(existing => existing.Id == session.Id))
        {
            throw new ArgumentException(
                "A session with this ID is already stored.",
                nameof(session));
        }

        _sessions.Add(session);
    }

    /// <inheritdoc />
    public IReadOnlyList<TrainingSession> GetAll()
    {
        return new List<TrainingSession>(_sessions).AsReadOnly();
    }

    public TrainingSession GetById(Guid sessionId)
    {
        TrainingSession? session = _sessions.FirstOrDefault(item => item.Id == sessionId);
        
        return session ?? throw new ArgumentException(
            "Training Session not found.", nameof(session));
    }

    public void Update(TrainingSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        
        int index = _sessions.FindIndex(item => item.Id == session.Id);
        
        if (index <  0)
        {
            throw new ArgumentException(
                "Training Session Not Found.", nameof(session));
        }
        
        _sessions[index] = session;
    }
}