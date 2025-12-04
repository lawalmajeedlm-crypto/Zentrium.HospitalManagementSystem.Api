using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IDepartmentRepository : IGenericRepository<Department>
    {
        Task<IEnumerable<Department>> SearchDepartmentsAsync(string keyword);
        Task<Department> GetDepartmentWithDetailsAsync(int departmentId);
        Task<IEnumerable<Department>> GetDepartmentsByHospitalIdAsync(int hospitalId);
        Task<IEnumerable<Department>> GetActiveDepartmentsAsync();
        Task<bool> DepartmentExistsAsync(string name);
    }
}
