using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class VitalRepository : GenericRepository<Vital>, IVitalRepository
    {
        private readonly ApplicationDbContext _context;

        public VitalRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Vital>> GetVitalsByPatientIdAsync(int patientId)
        {
            return await _context.Vitals
                .Where(v => v.PatientId == patientId)
                .OrderByDescending(v => v.RecordedAt)
                .ToListAsync();
        }

        public async Task<Vital> GetLatestVitalByPatientIdAsync(int patientId)
        {
            return await _context.Vitals
                .Where(v => v.PatientId == patientId)
                .OrderByDescending(v => v.RecordedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Vital>> GetVitalsByVisitIdAsync(int visitId)
        {
            return await _context.Vitals
                .Where(v => v.VisitId == visitId)
                .OrderByDescending(v => v.RecordedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Vital>> GetVitalsByDateAsync(DateTime date)
        {
            return await _context.Vitals
                .Where(v => v.RecordedAt.Date == date.Date)
                .ToListAsync();
        }
    }
}
