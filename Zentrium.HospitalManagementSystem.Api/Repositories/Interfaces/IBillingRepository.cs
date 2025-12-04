using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IBillingRepository : IGenericRepository<Billing>
    {
        Task<IEnumerable<Billing>> GetBillingsByPatientIdAsync(int patientId);
        Task<IEnumerable<Billing>> GetBillingsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Billing> GetBillingWithDetailsAsync(int billingId);
        Task<IEnumerable<Billing>> GetUnpaidBillingsAsync(int patientId);
        Task<decimal> GetTotalAmountByPatientIdAsync(int patientId);
        Task<IEnumerable<Billing>> SearchBillingsAsync(string keyword);
    }
}
