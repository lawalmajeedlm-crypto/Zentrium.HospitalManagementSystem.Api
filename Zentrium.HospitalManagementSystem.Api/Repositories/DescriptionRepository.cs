using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class DescriptionRepository : GenericRepository<Description>, IDescriptionRepository
    {
        private readonly ApplicationDbContext _context;

        public DescriptionRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Description>> GetDescriptionsByPatientIdAsync(int patientId)
        {
            return await _context.Descriptions
                .Include(d => d.Patient)
                .Where(d => d.PatientId == patientId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Description>> GetDescriptionsByDoctorIdAsync(int doctorId)
        {
            return await _context.Descriptions
                .Include(d => d.Doctor)
                .Where(d => d.DoctorId == doctorId)
                .ToListAsync();
        }

        public async Task<Description> GetDescriptionWithDetailsAsync(int descriptionId)
        {
            return await _context.Descriptions
                .Include(d => d.Patient)
                .Include(d => d.Doctor)
                .Include(d => d.MedicalRecord)
                .FirstOrDefaultAsync(d => d.Id == descriptionId);
        }

        public async Task<IEnumerable<Description>> SearchDescriptionsAsync(string keyword)
        {
            return await _context.Descriptions
                .Where(d => d.Content.Contains(keyword))
                .ToListAsync();
        }
    }
}
