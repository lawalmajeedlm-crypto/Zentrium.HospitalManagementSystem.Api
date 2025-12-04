using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IDescriptionRepository : IGenericRepository<Description>
    {
        Task<IEnumerable<Description>> SearchDescriptionsAsync(string keyword);
        Task<Description> GetDescriptionWithDetailsAsync(int descriptionId);
        Task<IEnumerable<Description>> GetDescriptionsByEntityIdAsync(int entityId);
        Task<IEnumerable<Description>> GetDescriptionsByTypeAsync(string type);
        Task<bool> DescriptionExistsAsync(string content);
    }
}
