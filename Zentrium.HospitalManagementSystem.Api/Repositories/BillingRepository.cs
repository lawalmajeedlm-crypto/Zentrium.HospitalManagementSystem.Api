using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class BillingRepository : GenericRepository<Billing>, IBillingRepository
    {
        private readonly ApplicationDbContext _context;

        public BillingRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Billing>> GetBillsByPatientIdAsync(int patientId)
        {
            return await _context.Billings
                .Include(b => b.Patient)
                .Include(b => b.Payments)
                .Where(b => b.PatientId == patientId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Billing>> GetOutstandingBillsAsync()
        {
            return await _context.Billings
                .Include(b => b.Patient)
                .Where(b => !b.IsPaid)
                .ToListAsync();
        }

        public async Task<Billing> GetBillingWithDetailsAsync(int billingId)
        {
            return await _context.Billings
                .Include(b => b.Patient)
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.Id == billingId);
        }

        public async Task<IEnumerable<Billing>> GetBillsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Billings
                .Include(b => b.Patient)
                .Where(b => b.Date >= startDate && b.Date <= endDate)
                .ToListAsync();
        }
    }
}
