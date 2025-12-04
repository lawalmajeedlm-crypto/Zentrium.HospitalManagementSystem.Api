using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByBillingIdAsync(int billingId)
        {
            return await _context.Payments
                .Include(p => p.Billing)
                .Where(p => p.BillingId == billingId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByPatientIdAsync(int patientId)
        {
            return await _context.Payments
                .Include(p => p.Billing)
                .ThenInclude(b => b.Patient)
                .Where(p => p.Billing.PatientId == patientId)
                .ToListAsync();
        }

        public async Task<Payment> GetPaymentWithDetailsAsync(int paymentId)
        {
            return await _context.Payments
                .Include(p => p.Billing)
                .ThenInclude(b => b.Patient)
                .FirstOrDefaultAsync(p => p.Id == paymentId);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.Payments
                .Include(p => p.Billing)
                .Where(p => p.Date >= startDate && p.Date <= endDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalPaymentsByPatientIdAsync(int patientId)
        {
            return await _context.Payments
                .Where(p => p.Billing.PatientId == patientId)
                .SumAsync(p => p.Amount);
        }
    }
}
