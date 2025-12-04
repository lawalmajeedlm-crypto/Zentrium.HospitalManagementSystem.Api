using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IDiagnosisRepository : IGenericRepository<Diagnosis>
    {
        Task<IEnumerable<Diagnosis>> GetDiagnosesByPatientIdAsync(int patientId);
        Task<IEnumerable<Diagnosis>> GetDiagnosesByDoctorIdAsync(int doctorId);
        Task<Diagnosis> GetDiagnosisWithDetailsAsync(int diagnosisId);
        Task<IEnumerable<Diagnosis>> GetDiagnosesByDateAsync(DateTime date);
        Task<IEnumerable<Diagnosis>> GetDiagnosesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<Diagnosis>> SearchDiagnosesAsync(string keyword);
    }
}
