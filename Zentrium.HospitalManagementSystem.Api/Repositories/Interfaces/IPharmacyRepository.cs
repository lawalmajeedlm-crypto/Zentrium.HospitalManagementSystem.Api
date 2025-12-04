using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IPharmacyRepository : IGenericRepository<Pharmacy>
    {
        Task<IEnumerable<Pharmacy>> SearchPharmaciesAsync(string keyword);
        Task<Pharmacy> GetPharmacyWithDetailsAsync(int pharmacyId);
        Task<IEnumerable<Pharmacy>> GetPharmaciesByHospitalIdAsync(int hospitalId);
        Task<IEnumerable<Pharmacy>> GetPharmaciesByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<Pharmacy>> GetActivePharmaciesAsync();
        Task<IEnumerable<Pharmacy>> GetPharmaciesByDateAsync(DateTime date);
    }
}
