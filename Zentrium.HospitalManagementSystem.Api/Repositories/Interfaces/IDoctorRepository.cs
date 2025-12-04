using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<IEnumerable<Doctor>> SearchDoctorsAsync(string keyword);
        Task<Doctor> GetDoctorWithDetailsAsync(int doctorId);
        Task<IEnumerable<Doctor>> GetDoctorsByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<Doctor>> GetDoctorsByHospitalIdAsync(int hospitalId);
        Task<IEnumerable<Doctor>> GetDoctorsBySpecializationAsync(string specialization);
        Task<IEnumerable<Doctor>> GetActiveDoctorsAsync();
    }
}
