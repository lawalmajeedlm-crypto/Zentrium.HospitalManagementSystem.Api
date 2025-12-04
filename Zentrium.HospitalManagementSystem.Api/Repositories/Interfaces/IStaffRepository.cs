using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IStaffRepository : IGenericRepository<Staff>
    {
        Task<IEnumerable<Staff>> SearchStaffAsync(string keyword);
        Task<Staff> GetStaffWithDetailsAsync(int staffId);
        Task<IEnumerable<Staff>> GetStaffByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<Staff>> GetStaffByHospitalIdAsync(int hospitalId);
        Task<IEnumerable<Staff>> GetActiveStaffAsync();
        Task<bool> StaffExistsAsync(string email);
    }
}
