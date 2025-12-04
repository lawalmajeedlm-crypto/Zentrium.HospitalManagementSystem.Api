using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class VisitRepository : GenericRepository<Visit>, IVisitRepository
    {
        private readonly ApplicationDbContext _context;

        public VisitRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Visit>> GetVisitsByPatientIdAsync(int patientId)
        {
            return await _context.Visits
                .Include(v => v.Patient)
                .Include(v => v.Doctor)
                .Where(v => v.PatientId == patientId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Visit>> GetVisitsByDoctorIdAsync(int doctorId)
        {
            return await _context.Visits
                .Include(v => v.Patient)
                .Include(v => v.Doctor)
                .Where(v => v.DoctorId == doctorId)
                .ToListAsync();
        }

        public async Task<Visit> GetVisitWithDetailsAsync(int visitId)
        {
            return await _context.Visits
                .Include(v => v.Patient)
                .Include(v => v.Doctor)
                .Include(v => v.Vitals)
                .Include(v => v.Diagnoses)
                .Include(v => v.MedicalRecords)
                .FirstOrDefaultAsync(v => v.Id == visitId);
        }

        public async Task<IEnumerable<Visit>> GetVisitsByDateAsync(DateTime date)
        {
            return await _context.Visits
                .Include(v => v.Patient)
                .Include(v => v.Doctor)
                .Where(v => v.Date.Date == date.Date)
                .ToListAsync();
        }
    }
}
