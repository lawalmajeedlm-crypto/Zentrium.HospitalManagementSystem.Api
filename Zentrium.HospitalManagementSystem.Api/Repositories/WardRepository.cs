using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class WardRepository : GenericRepository<Ward>, IWardRepository
    {
        private readonly ApplicationDbContext _context;

        public WardRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Ward>> GetWardsByDepartmentIdAsync(int departmentId)
        {
            return await _context.Wards
                .Include(w => w.Beds)
                .Where(w => w.DepartmentId == departmentId)
                .ToListAsync();
        }

        public async Task<Ward> GetWardWithBedsAsync(int wardId)
        {
            return await _context.Wards
                .Include(w => w.Beds)
                .FirstOrDefaultAsync(w => w.Id == wardId);
        }

        public async Task<IEnumerable<Ward>> GetAvailableWardsAsync()
        {
            return await _context.Wards
                .Include(w => w.Beds)
                .Where(w => w.Beds.Any(b => b.IsOccupied == false))
                .ToListAsync();
        }

        public async Task<Ward> GetWardWithDetailsAsync(int wardId)
        {
            return await _context.Wards
                .Include(w => w.Beds)
                .Include(w => w.Department)
                .FirstOrDefaultAsync(w => w.Id == wardId);
        }
    }
}
