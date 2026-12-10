namespace ITCS_3112_Project.Domain;

using System;

// What the head coach sees on screen after an export.
public sealed class RosterExportResult
{
    public string FilePath { get; }
    public int PlayerCount { get; }
    public DateTime GeneratedAt { get; }

    public RosterExportResult(string filePath, int playerCount, DateTime generatedAt)
    {
        FilePath    = filePath;
        PlayerCount = playerCount;
        GeneratedAt = generatedAt;
    }
}
