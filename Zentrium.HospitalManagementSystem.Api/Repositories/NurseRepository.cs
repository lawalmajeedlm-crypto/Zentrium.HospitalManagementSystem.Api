using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class NurseRepository : GenericRepository<Nurse>, INurseRepository
    {
        private readonly ApplicationDbContext _context;

        public NurseRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Nurse>> GetNursesByWardIdAsync(int wardId)
        {
            return await _context.Nurses
                .Include(n => n.Ward)
                .Where(n => n.WardId == wardId)
                .ToListAsync();
        }

        public async Task<Nurse> GetNurseWithDetailsAsync(int nurseId)
        {
            return await _context.Nurses
                .Include(n => n.Ward)
                .Include(n => n.Shifts)
                .FirstOrDefaultAsync(n => n.Id == nurseId);
        }

        public async Task<IEnumerable<Nurse>> SearchNursesAsync(string keyword)
        {
            return await _context.Nurses
                .Where(n => n.FirstName.Contains(keyword) || n.LastName.Contains(keyword))
                .ToListAsync();
        }

        public async Task<IEnumerable<Nurse>> GetNursesByDepartmentIdAsync(int departmentId)
        {
            return await _context.Nurses
                .Include(n => n.Department)
                .Where(n => n.DepartmentId == departmentId)
                .ToListAsync();
        }
    }
}
