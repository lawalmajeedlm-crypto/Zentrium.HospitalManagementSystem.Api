using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class LabRepository : GenericRepository<LabReport>, ILabRepository
    {
        private readonly ApplicationDbContext _context;

        public LabRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LabReport>> GetLabReportsByPatientIdAsync(int patientId)
        {
            return await _context.LabReports
                .Include(l => l.Patient)
                .Where(l => l.PatientId == patientId)
                .ToListAsync();
        }

        public async Task<IEnumerable<LabReport>> GetLabReportsByDoctorIdAsync(int doctorId)
        {
            return await _context.LabReports
                .Include(l => l.Doctor)
                .Where(l => l.DoctorId == doctorId)
                .ToListAsync();
        }

        public async Task<LabReport> GetLabReportWithDetailsAsync(int labReportId)
        {
            return await _context.LabReports
                .Include(l => l.Patient)
                .Include(l => l.Doctor)
                .Include(l => l.TestResults)
                .FirstOrDefaultAsync(l => l.Id == labReportId);
        }

        public async Task<IEnumerable<LabReport>> GetLabReportsByDateAsync(DateTime date)
        {
            return await _context.LabReports
                .Include(l => l.Patient)
                .Include(l => l.Doctor)
                .Where(l => l.Date.Date == date.Date)
                .ToListAsync();
        }
    }
}
