using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class HospitalRepository : GenericRepository<Hospital>, IHospitalRepository
    {
        private readonly ApplicationDbContext _context;

        public HospitalRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Hospital> GetHospitalWithDepartmentsAsync(int hospitalId)
        {
            return await _context.Hospitals
                .Include(h => h.Departments)
                .FirstOrDefaultAsync(h => h.Id == hospitalId);
        }

        public async Task<Hospital> GetHospitalWithStaffAsync(int hospitalId)
        {
            return await _context.Hospitals
                .Include(h => h.Staffs)
                .Include(h => h.Doctors)
                .Include(h => h.Nurses)
                .FirstOrDefaultAsync(h => h.Id == hospitalId);
        }

        public async Task<IEnumerable<Hospital>> SearchHospitalsAsync(string keyword)
        {
            return await _context.Hospitals
                .Where(h => h.Name.Contains(keyword) || h.Location.Contains(keyword))
                .ToListAsync();
        }

        public async Task<IEnumerable<Hospital>> GetHospitalsWithWardsAsync()
        {
            return await _context.Hospitals
                .Include(h => h.Wards)
                .ToListAsync();
        }

        public async Task<Hospital> GetHospitalWithDetailsAsync(int hospitalId)
        {
            return await _context.Hospitals
                .Include(h => h.Departments)
                .Include(h => h.Staffs)
                .Include(h => h.Doctors)
                .Include(h => h.Nurses)
                .Include(h => h.Wards)
                .FirstOrDefaultAsync(h => h.Id == hospitalId);
        }
    }
}
