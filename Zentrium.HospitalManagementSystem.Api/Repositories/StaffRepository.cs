using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class StaffRepository : GenericRepository<Staff>, IStaffRepository
    {
        private readonly ApplicationDbContext _context;

        public StaffRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Staff>> GetStaffByDepartmentIdAsync(int departmentId)
        {
            return await _context.Staffs
                .Include(s => s.Department)
                .Where(s => s.DepartmentId == departmentId)
                .ToListAsync();
        }

        public async Task<Staff> GetStaffWithDetailsAsync(int staffId)
        {
            return await _context.Staffs
                .Include(s => s.Department)
                .Include(s => s.Shifts)
                .FirstOrDefaultAsync(s => s.Id == staffId);
        }

        public async Task<IEnumerable<Staff>> SearchStaffAsync(string keyword)
        {
            return await _context.Staffs
                .Where(s => s.FirstName.Contains(keyword) || s.LastName.Contains(keyword))
                .ToListAsync();
        }

        public async Task<IEnumerable<Staff>> GetActiveStaffAsync()
        {
            return await _context.Staffs
                .Where(s => s.IsActive)
                .ToListAsync();
        }
    }
}
