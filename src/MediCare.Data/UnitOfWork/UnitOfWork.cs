using System.Data;

using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data;

/// <summary>
/// One unit of work per web request. Dependency injection owns the context lifetime,
/// so this class does not dispose the context.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Specializations = new SpecializationRepository(context);
        Doctors = new DoctorRepository(context);
        Patients = new PatientRepository(context);
        Appointments = new AppointmentRepository(context);
        Schedules = new ScheduleRepository(context);
        Vacations = new VacationRepository(context);
        MedicalRecords = new MedicalRecordRepository(context);
        Prescriptions = new PrescriptionRepository(context);
        MedicalFiles = new Repository<MedicalFile>(context);
        PrescriptionItems = new Repository<PrescriptionItem>(context);
        ClinicSettings = new Repository<ClinicSettings>(context);
        NotificationReceipts = new Repository<NotificationReceipt>(context);
    }

    public ISpecializationRepository Specializations { get; }

    public IDoctorRepository Doctors { get; }

    public IPatientRepository Patients { get; }

    public IAppointmentRepository Appointments { get; }

    public IScheduleRepository Schedules { get; }

    public IVacationRepository Vacations { get; }

    public IMedicalRecordRepository MedicalRecords { get; }

    public IPrescriptionRepository Prescriptions { get; }

    public IRepository<MedicalFile> MedicalFiles { get; }

    public IRepository<PrescriptionItem> PrescriptionItems { get; }

    public IRepository<ClinicSettings> ClinicSettings { get; }

    public IRepository<NotificationReceipt> NotificationReceipts { get; }

    public async Task<T> ExecuteInSerializableTransactionAsync<T>(Func<Task<T>> action)
    {
        if (_context.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory")
        {
            return await action();
        }

        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var result = await action();
            await transaction.CommitAsync();
            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public Task<int> SaveChangesAsync()
    {
        return _context.SaveChangesAsync();
    }
}
