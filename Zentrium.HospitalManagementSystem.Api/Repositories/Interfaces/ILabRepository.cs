using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface ILabRepository : IGenericRepository<Lab>
    {
        Task<IEnumerable<Lab>> SearchLabsAsync(string keyword);
        Task<Lab> GetLabWithDetailsAsync(int labId);
        Task<IEnumerable<Lab>> GetLabsByHospitalIdAsync(int hospitalId);
        Task<IEnumerable<Lab>> GetLabsByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<Lab>> GetActiveLabsAsync();
        Task<IEnumerable<Lab>> GetLabsByDateAsync(DateTime date);
    }
}
