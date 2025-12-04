using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IMedicalRecordRepository : IGenericRepository<MedicalRecord>
    {
        Task<IEnumerable<MedicalRecord>> GetRecordsByPatientIdAsync(int patientId);
        Task<IEnumerable<MedicalRecord>> GetRecordsByDoctorIdAsync(int doctorId);
        Task<MedicalRecord> GetRecordWithDetailsAsync(int recordId);
        Task<IEnumerable<MedicalRecord>> GetRecordsByDateAsync(DateTime date);
        Task<IEnumerable<MedicalRecord>> GetRecordsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<MedicalRecord>> SearchRecordsAsync(string keyword);
    }
}
