using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IHospitalRepository : IGenericRepository<Hospital>
    {
        Task<IEnumerable<Hospital>> SearchHospitalsAsync(string keyword);
        Task<Hospital> GetHospitalWithDetailsAsync(int hospitalId);
        Task<IEnumerable<Hospital>> GetHospitalsByLocationAsync(string location);
        Task<IEnumerable<Hospital>> GetActiveHospitalsAsync();
        Task<bool> HospitalExistsAsync(string name);
    }
}
