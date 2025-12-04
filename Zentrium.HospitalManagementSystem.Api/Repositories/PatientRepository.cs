using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        private readonly ApplicationDbContext _context;

        public PatientRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetPatientsByDoctorIdAsync(int doctorId)
        {
            return await _context.Patients
                .Include(p => p.Appointments)
                .Where(p => p.Appointments.Any(a => a.DoctorId == doctorId))
                .ToListAsync();
        }

        public async Task<Patient> GetPatientWithMedicalRecordsAsync(int patientId)
        {
            return await _context.Patients
                .Include(p => p.MedicalRecords)
                .Include(p => p.Visits)
                .FirstOrDefaultAsync(p => p.Id == patientId);
        }

        public async Task<IEnumerable<Patient>> SearchPatientsAsync(string keyword)
        {
            return await _context.Patients
                .Where(p => p.FirstName.Contains(keyword) || p.LastName.Contains(keyword))
                .ToListAsync();
        }
    }
}
