using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetPaymentsByPatientIdAsync(int patientId);
        Task<IEnumerable<Payment>> GetPaymentsByHospitalIdAsync(int hospitalId);
        Task<IEnumerable<Payment>> GetPaymentsByDateAsync(DateTime date);
        Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Payment> GetPaymentWithDetailsAsync(int paymentId);
        Task<IEnumerable<Payment>> GetPendingPaymentsAsync();
        Task<IEnumerable<Payment>> SearchPaymentsAsync(string keyword);
        Task<bool> PaymentExistsAsync(string referenceNumber);
    }
}
