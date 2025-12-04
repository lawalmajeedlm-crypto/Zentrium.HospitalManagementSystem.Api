using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class DepartmentRepository : GenericRepository<Department>, IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsWithStaffAsync()
        {
            return await _context.Departments
                .Include(d => d.Staffs)
                .ToListAsync();
        }

        public async Task<Department> GetDepartmentWithDetailsAsync(int departmentId)
        {
            return await _context.Departments
                .Include(d => d.Staffs)
                .Include(d => d.Doctors)
                .Include(d => d.Nurses)
                .Include(d => d.Wards)
                .FirstOrDefaultAsync(d => d.Id == departmentId);
        }

        public async Task<IEnumerable<Department>> SearchDepartmentsAsync(string keyword)
        {
            return await _context.Departments
                .Where(d => d.Name.Contains(keyword) || d.Description.Contains(keyword))
                .ToListAsync();
        }

        public async Task<bool> DepartmentExistsAsync(string name)
        {
            return await _context.Departments
                .AnyAsync(d => d.Name.ToLower() == name.ToLower());
        }
    }
}
