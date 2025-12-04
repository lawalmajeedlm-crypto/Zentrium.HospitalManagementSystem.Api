using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IVitalRepository : IGenericRepository<Vital>
    {
        Task<IEnumerable<Vital>> GetVitalsByPatientIdAsync(int patientId);
        Task<IEnumerable<Vital>> GetVitalsByVisitIdAsync(int visitId);
        Task<Vital> GetLatestVitalByPatientIdAsync(int patientId);
        Task<IEnumerable<Vital>> GetVitalsByDateAsync(DateTime date);
        Task<IEnumerable<Vital>> GetVitalsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<Vital>> SearchVitalsAsync(string keyword);
    }
}
