using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IVisitRepository : IGenericRepository<Visit>
    {
        Task<IEnumerable<Visit>> GetVisitsByPatientIdAsync(int patientId);
        Task<IEnumerable<Visit>> GetVisitsByDoctorIdAsync(int doctorId);
        Task<Visit> GetVisitWithDetailsAsync(int visitId);
        Task<IEnumerable<Visit>> GetVisitsByDateAsync(DateTime date);
        Task<IEnumerable<Visit>> GetVisitsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<Visit>> GetUpcomingVisitsAsync(int patientId);
        Task<IEnumerable<Visit>> SearchVisitsAsync(string keyword);
    }
}
