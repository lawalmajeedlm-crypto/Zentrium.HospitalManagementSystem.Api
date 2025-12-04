using Microsoft.AspNetCore.DataProtection.Repositories;
using System.Threading.Tasks;
using Zentrium.HospitalManagementSystem.Api.Data;
using Zentrium.HospitalManagementSystem.Api.Interfaces;

namespace Zentrium.HospitalManagementSystem.Api.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(
            ApplicationDbContext context,
            IDoctorRepository doctors,
            IPatientRepository patients,
            INurseRepository nurses,
            IReceptionistRepository receptionists,
            IStaffRepository staffs,
            IUserRepository users,
            IVisitRepository visits,
            IVitalRepository vitals,
            IMedicalRecordRepository medicalRecords,
            IDiagnosisRepository diagnoses,
            IDescriptionRepository descriptions,
            IHospitalRepository hospitals,
            IDepartmentRepository departments,
            IWardRepository wards,
            IInventoryRepository inventory,
            IHMORepository hmos,
            IPaymentRepository payments
        )
        {
            _context = context;
            Doctors = doctors;
            Patients = patients;
            Nurses = nurses;
            Receptionists = receptionists;
            Staffs = staffs;
            Users = users;
            Visits = visits;
            Vitals = vitals;
            MedicalRecords = medicalRecords;
            Diagnoses = diagnoses;
            Descriptions = descriptions;
            Hospitals = hospitals;
            Departments = departments;
            Wards = wards;
            Inventory = inventory;
            HMOs = hmos;
            Payments = payments;
        }

        public IDoctorRepository Doctors { get; }
        public IPatientRepository Patients { get; }
        public INurseRepository Nurses { get; }
        public IReceptionistRepository Receptionists { get; }
        public IStaffRepository Staffs { get; }
        public IUserRepository Users { get; }
        public IVisitRepository Visits { get; }
        public IVitalRepository Vitals { get; }
        public IMedicalRecordRepository MedicalRecords { get; }
        public IDiagnosisRepository Diagnoses { get; }
        public IDescriptionRepository Descriptions { get; }
        public IHospitalRepository Hospitals { get; }
        public IDepartmentRepository Departments { get; }
        public IWardRepository Wards { get; }
        public IInventoryRepository Inventory { get; }
        public IHMORepository HMOs { get; }
        public IPaymentRepository Payments { get; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
