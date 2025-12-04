using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IInventoryRepository : IGenericRepository<Inventory>
    {
        Task<IEnumerable<Inventory>> GetItemsByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<Inventory>> GetItemsByPharmacyIdAsync(int pharmacyId);
        Task<Inventory> GetItemWithDetailsAsync(int itemId);
        Task<IEnumerable<Inventory>> GetLowStockItemsAsync(int threshold);
        Task<IEnumerable<Inventory>> SearchItemsAsync(string keyword);
        Task<bool> ItemExistsAsync(string name);
    }
}
