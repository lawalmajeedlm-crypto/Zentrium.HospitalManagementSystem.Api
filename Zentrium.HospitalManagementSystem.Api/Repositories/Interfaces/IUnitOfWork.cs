using System;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Repositories;

namespace Zentrium.HospitalManagementSystem.Api.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IDoctorRepository Doctors { get; }
        IPatientRepository Patients { get; }
        INurseRepository Nurses { get; }
        IReceptionistRepository Receptionists { get; }
        IStaffRepository Staffs { get; }
        IUserRepository Users { get; }
        IVisitRepository Visits { get; }
        IVitalRepository Vitals { get; }
        IMedicalRecordRepository MedicalRecords { get; }
        IDiagnosisRepository Diagnoses { get; }
        IDescriptionRepository Descriptions { get; }
        IHospitalRepository Hospitals { get; }
        IDepartmentRepository Departments { get; }
        IWardRepository Wards { get; }
        IInventoryRepository Inventory { get; }
        IHMORepository HMOs { get; }
        IPaymentRepository Payments { get; }

        Task<int> CompleteAsync();
    }
}
