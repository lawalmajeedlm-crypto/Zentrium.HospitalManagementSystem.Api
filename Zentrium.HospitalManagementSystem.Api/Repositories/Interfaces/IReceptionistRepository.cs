using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IReceptionistRepository : IGenericRepository<Receptionist>
    {
        Task<IEnumerable<Receptionist>> SearchReceptionistsAsync(string keyword);
        Task<Receptionist> GetReceptionistWithDetailsAsync(int receptionistId);
        Task<IEnumerable<Receptionist>> GetReceptionistsByHospitalIdAsync(int hospitalId);
        Task<IEnumerable<Receptionist>> GetReceptionistsByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<Receptionist>> GetActiveReceptionistsAsync();
    }
}
