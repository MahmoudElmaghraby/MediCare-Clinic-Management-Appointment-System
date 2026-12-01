using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

/// <summary>
/// Appointment repository. Add methods here when a query is specific to this table.
/// </summary>
public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public Task<List<Appointment>> FindOverlappingAsync(int doctorId, DateTime start, DateTime end)
    {
        return DbSet
            .Where(appointment => appointment.DoctorId == doctorId
                && appointment.Status != AppointmentStatus.Cancelled
                && appointment.StartAt < end
                && appointment.EndAt > start)
            .ToListAsync();
    }

    public Task<List<Appointment>> ListForDoctorAsync(int doctorId)
    {
        return DbSet
            .Include(appointment => appointment.Patient)
            .ThenInclude(patient => patient!.User)
            .Where(appointment => appointment.DoctorId == doctorId)
            .OrderBy(appointment => appointment.StartAt)
            .ToListAsync();
    }

    public Task<List<Appointment>> ListForPatientAsync(int patientId)
    {
        return DbSet
            .Include(appointment => appointment.Doctor)
            .ThenInclude(doctor => doctor!.User)
            .Include(appointment => appointment.Doctor)
            .ThenInclude(doctor => doctor!.Specialization)
            .Where(appointment => appointment.PatientId == patientId)
            .OrderByDescending(appointment => appointment.StartAt)
            .ToListAsync();
    }

    public Task<List<Appointment>> ListAllAsync()
    {
        return DbSet
            .Include(appointment => appointment.Doctor)
            .ThenInclude(doctor => doctor!.User)
            .Include(appointment => appointment.Doctor)
            .ThenInclude(doctor => doctor!.Specialization)
            .Include(appointment => appointment.Patient)
            .ThenInclude(patient => patient!.User)
            .OrderByDescending(appointment => appointment.StartAt)
            .ToListAsync();
    }
}
