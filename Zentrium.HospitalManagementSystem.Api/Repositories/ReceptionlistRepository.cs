using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class ReceptionistRepository : GenericRepository<Receptionist>, IReceptionistRepository
    {
        private readonly ApplicationDbContext _context;

        public ReceptionistRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Receptionist>> GetReceptionistsByDepartmentIdAsync(int departmentId)
        {
            return await _context.Receptionists
                .Include(r => r.Department)
                .Where(r => r.DepartmentId == departmentId)
                .ToListAsync();
        }

        public async Task<Receptionist> GetReceptionistWithDetailsAsync(int receptionistId)
        {
            return await _context.Receptionists
                .Include(r => r.Department)
                .Include(r => r.Shifts)
                .FirstOrDefaultAsync(r => r.Id == receptionistId);
        }

        public async Task<IEnumerable<Receptionist>> SearchReceptionistsAsync(string keyword)
        {
            return await _context.Receptionists
                .Where(r => r.FirstName.Contains(keyword) || r.LastName.Contains(keyword))
                .ToListAsync();
        }

        public async Task<IEnumerable<Receptionist>> GetReceptionistsOnDutyAsync(DateTime date)
        {
            return await _context.Receptionists
                .Include(r => r.Shifts)
                .Where(r => r.Shifts.Any(s => s.Date.Date == date.Date && s.IsActive))
                .ToListAsync();
        }
    }
}
