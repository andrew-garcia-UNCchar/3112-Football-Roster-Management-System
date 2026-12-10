namespace ITCS_3112_Project.Contracts;

using System.Collections.Generic;
using ITCS_3112_Project.Domain;

public interface IAcademicRecordRepository
{
    PlayerAcademicRecord? GetByStudentId(int studentId);
    IReadOnlyList<PlayerAcademicRecord> GetAll();
    void Save(PlayerAcademicRecord record);
}