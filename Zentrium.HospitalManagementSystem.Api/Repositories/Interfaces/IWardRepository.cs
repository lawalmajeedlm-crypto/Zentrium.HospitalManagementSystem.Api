using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IWardRepository : IGenericRepository<Ward>
    {
        Task<IEnumerable<Ward>> GetWardsByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<Ward>> GetWardsByHospitalIdAsync(int hospitalId);
        Task<Ward> GetWardWithDetailsAsync(int wardId);
        Task<IEnumerable<Ward>> GetAvailableWardsAsync();
        Task<IEnumerable<Ward>> SearchWardsAsync(string keyword);
        Task<bool> WardExistsAsync(string name);
    }
}
