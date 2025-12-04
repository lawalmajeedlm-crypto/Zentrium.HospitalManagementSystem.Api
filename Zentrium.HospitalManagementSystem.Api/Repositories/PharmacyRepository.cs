using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class PharmacyRepository : GenericRepository<Pharmacy>, IPharmacyRepository
    {
        private readonly ApplicationDbContext _context;

        public PharmacyRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Medicine>> GetAvailableMedicinesAsync()
        {
            return await _context.Medicines
                .Where(m => m.Quantity > 0)
                .ToListAsync();
        }

        public async Task<Medicine> GetMedicineByNameAsync(string name)
        {
            return await _context.Medicines
                .FirstOrDefaultAsync(m => m.Name.ToLower() == name.ToLower());
        }

        public async Task<IEnumerable<Pharmacy>> GetPharmaciesWithInventoryAsync()
        {
            return await _context.Pharmacies
                .Include(p => p.Medicines)
                .ToListAsync();
        }

        public async Task<Pharmacy> GetPharmacyWithDetailsAsync(int pharmacyId)
        {
            return await _context.Pharmacies
                .Include(p => p.Medicines)
                .Include(p => p.Staff)
                .FirstOrDefaultAsync(p => p.Id == pharmacyId);
        }
    }
}
