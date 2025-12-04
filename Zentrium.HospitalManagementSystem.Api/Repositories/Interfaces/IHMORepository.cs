using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IHMORepository : IGenericRepository<HMO>
    {
        Task<IEnumerable<HMO>> SearchHMOsAsync(string keyword);
        Task<HMO> GetHMOWithDetailsAsync(int hmoId);
        Task<IEnumerable<HMO>> GetHMOsByHospitalIdAsync(int hospitalId);
        Task<IEnumerable<HMO>> GetActiveHMOsAsync();
        Task<bool> HMOExistsAsync(string name);
    }
}
