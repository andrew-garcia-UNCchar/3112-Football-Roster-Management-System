namespace ITCS_3112_Project.Service;

using System.Collections.Generic;
using System.Linq;
using ITCS_3112_Project.Contracts;
using ITCS_3112_Project.Domain;

public class AcademicRecordRepository : IAcademicRecordRepository
{
    private readonly Dictionary<int, PlayerAcademicRecord> _records = new();

    public PlayerAcademicRecord? GetByStudentId(int studentId)
        => _records.TryGetValue(studentId, out var record) ? record : null;

    public IReadOnlyList<PlayerAcademicRecord> GetAll()
        => _records.Values.ToList().AsReadOnly();

    public void Save(PlayerAcademicRecord record)
        => _records[record.StudentId] = record;
}