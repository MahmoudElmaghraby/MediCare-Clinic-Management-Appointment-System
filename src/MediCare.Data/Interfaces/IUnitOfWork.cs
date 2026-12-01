using MediCare.Data.Entities;

namespace MediCare.Data.Interfaces;

/// <summary>
/// Groups repositories and saves them in one database call.
/// </summary>
public interface IUnitOfWork
{
    ISpecializationRepository Specializations { get; }

    IDoctorRepository Doctors { get; }

    IPatientRepository Patients { get; }

    IAppointmentRepository Appointments { get; }

    IScheduleRepository Schedules { get; }

    IVacationRepository Vacations { get; }

    IMedicalRecordRepository MedicalRecords { get; }

    IPrescriptionRepository Prescriptions { get; }

    IRepository<MedicalFile> MedicalFiles { get; }

    IRepository<PrescriptionItem> PrescriptionItems { get; }

    IRepository<ClinicSettings> ClinicSettings { get; }

    IRepository<NotificationReceipt> NotificationReceipts { get; }

    /// <summary>
    /// Runs work in a serializable transaction on SQL Server so two
    /// simultaneous bookings cannot both pass the overlap check. On
    /// providers without transactions (InMemory) it just runs the work.
    /// </summary>
    Task<T> ExecuteInSerializableTransactionAsync<T>(Func<Task<T>> action);

    Task<int> SaveChangesAsync();
}
