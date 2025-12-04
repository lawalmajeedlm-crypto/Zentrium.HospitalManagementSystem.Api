using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class HMORepository : GenericRepository<HMO>, IHMORepository
    {
        private readonly ApplicationDbContext _context;

        public HMORepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<HMO> GetHMOWithPatientsAsync(int hmoId)
        {
            return await _context.HMOs
                .Include(h => h.Patients)
                .FirstOrDefaultAsync(h => h.Id == hmoId);
        }

        public async Task<IEnumerable<HMO>> SearchHMOsAsync(string keyword)
        {
            return await _context.HMOs
                .Where(h => h.Name.Contains(keyword) || h.Description.Contains(keyword))
                .ToListAsync();
        }

        public async Task<IEnumerable<HMO>> GetActiveHMOsAsync()
        {
            return await _context.HMOs
                .Where(h => h.IsActive)
                .ToListAsync();
        }

        public async Task<HMO> GetHMOWithDetailsAsync(int hmoId)
        {
            return await _context.HMOs
                .Include(h => h.Patients)
                .Include(h => h.Contracts)
                .Include(h => h.Departments)
                .FirstOrDefaultAsync(h => h.Id == hmoId);
        }
    }
}
