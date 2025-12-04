using System.Collections.Generic;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Models;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IPatientRepository : IGenericRepository<Patient>
    {
        Task<IEnumerable<Patient>> SearchPatientsAsync(string keyword);
        Task<Patient> GetPatientWithDetailsAsync(int patientId);
        Task<IEnumerable<Patient>> GetPatientsByDoctorIdAsync(int doctorId);
        Task<IEnumerable<Patient>> GetPatientsByDepartmentIdAsync(int departmentId);
        Task<IEnumerable<Patient>> GetPatientsByHMOIdAsync(int hmoId);
        Task<IEnumerable<Patient>> GetActivePatientsAsync();
    }
}
