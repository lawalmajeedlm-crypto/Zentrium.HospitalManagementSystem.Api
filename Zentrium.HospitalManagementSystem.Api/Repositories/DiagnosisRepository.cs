using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class DiagnosisRepository : GenericRepository<Diagnosis>, IDiagnosisRepository
    {
        private readonly ApplicationDbContext _context;

        public DiagnosisRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Diagnosis>> GetDiagnosesByPatientIdAsync(int patientId)
        {
            return await _context.Diagnoses
                .Include(d => d.Patient)
                .Include(d => d.Doctor)
                .Where(d => d.PatientId == patientId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Diagnosis>> GetDiagnosesByDoctorIdAsync(int doctorId)
        {
            return await _context.Diagnoses
                .Include(d => d.Patient)
                .Where(d => d.DoctorId == doctorId)
                .ToListAsync();
        }

        public async Task<Diagnosis> GetDiagnosisWithDetailsAsync(int diagnosisId)
        {
            return await _context.Diagnoses
                .Include(d => d.Patient)
                .Include(d => d.Doctor)
                .Include(d => d.MedicalRecord)
                .FirstOrDefaultAsync(d => d.Id == diagnosisId);
        }

        public async Task<IEnumerable<Diagnosis>> GetDiagnosesByDateAsync(DateTime date)
        {
            return await _context.Diagnoses
                .Include(d => d.Patient)
                .Include(d => d.Doctor)
                .Where(d => d.Date.Date == date.Date)
                .ToListAsync();
        }
    }
}
