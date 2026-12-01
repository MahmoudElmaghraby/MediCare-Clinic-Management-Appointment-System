using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

/// <summary>
/// Medical record repository.
/// </summary>
public class MedicalRecordRepository : Repository<MedicalRecord>, IMedicalRecordRepository
{
    public MedicalRecordRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public Task<MedicalRecord?> GetByAppointmentIdAsync(int appointmentId)
    {
        return DbSet
            .Include(record => record.Files)
            .FirstOrDefaultAsync(record => record.AppointmentId == appointmentId);
    }

    public Task<List<MedicalRecord>> ListForPatientAsync(int patientId)
    {
        return DbSet
            .Include(record => record.Doctor)
            .ThenInclude(doctor => doctor!.User)
            .Include(record => record.Files)
            .Where(record => record.PatientId == patientId)
            .OrderByDescending(record => record.CreatedAt)
            .ToListAsync();
    }
}
