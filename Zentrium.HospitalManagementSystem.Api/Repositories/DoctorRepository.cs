using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly ApplicationDbContext _context;

        public DoctorRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetDoctorsByDepartmentAsync(int departmentId)
        {
            return await _context.Doctors
                .Where(d => d.DepartmentId == departmentId)
                .ToListAsync();
        }

        public async Task<Doctor> GetDoctorWithAppointmentsAsync(int doctorId)
        {
            return await _context.Doctors
                .Include(d => d.Appointments)
                .FirstOrDefaultAsync(d => d.Id == doctorId);
        }

        public async Task<IEnumerable<Doctor>> SearchDoctorsAsync(string keyword)
        {
            return await _context.Doctors
                .Where(d => d.FirstName.Contains(keyword) || d.LastName.Contains(keyword))
                .ToListAsync();
        }
    }
}
