using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface INurseRepository : IGenericRepository<Nurse>
    {
        Task<IEnumerable<Nurse>> SearchNursesAsync(string keyword);
        Task<Nurse> GetNurseWithDetailsAsync(int nurseId);
        Task<IEnumerable<Nurse>> GetNursesByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<Nurse>> GetNursesByHospitalIdAsync(int hospitalId);
        Task<IEnumerable<Nurse>> GetNursesByWardIdAsync(int wardId);
        Task<IEnumerable<Nurse>> GetActiveNursesAsync();
    }
}
