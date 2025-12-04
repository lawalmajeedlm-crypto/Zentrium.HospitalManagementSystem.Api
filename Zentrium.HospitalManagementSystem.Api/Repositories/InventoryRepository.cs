using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class InventoryRepository : GenericRepository<Medicine>, IInventoryRepository
    {
        private readonly ApplicationDbContext _context;

        public InventoryRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Medicine>> GetLowStockMedicinesAsync(int threshold)
        {
            return await _context.Medicines
                .Where(m => m.Quantity <= threshold)
                .ToListAsync();
        }

        public async Task<Medicine> GetMedicineByIdAsync(int medicineId)
        {
            return await _context.Medicines
                .FirstOrDefaultAsync(m => m.Id == medicineId);
        }

        public async Task<IEnumerable<Medicine>> GetExpiredMedicinesAsync()
        {
            return await _context.Medicines
                .Where(m => m.ExpiryDate < DateTime.UtcNow)
                .ToListAsync();
        }

        public async Task<IEnumerable<Medicine>> SearchMedicinesAsync(string keyword)
        {
            return await _context.Medicines
                .Where(m => m.Name.Contains(keyword) || m.Description.Contains(keyword))
                .ToListAsync();
        }

        public async Task UpdateStockAsync(int medicineId, int newQuantity)
        {
            var medicine = await _context.Medicines.FindAsync(medicineId);
            if (medicine != null)
            {
                medicine.Quantity = newQuantity;
                _context.Medicines.Update(medicine);
            }
        }
    }
}
