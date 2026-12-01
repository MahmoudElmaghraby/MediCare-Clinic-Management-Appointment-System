using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

/// <summary>
/// Prescription repository.
/// </summary>
public class PrescriptionRepository : Repository<Prescription>, IPrescriptionRepository
{
    public PrescriptionRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public Task<Prescription?> GetByAppointmentIdAsync(int appointmentId)
    {
        return DbSet
            .Include(prescription => prescription.Items)
            .FirstOrDefaultAsync(prescription => prescription.AppointmentId == appointmentId);
    }

    public Task<Prescription?> GetWithItemsAsync(int prescriptionId)
    {
        return DbSet
            .Include(prescription => prescription.Items)
            .Include(prescription => prescription.Doctor)
            .ThenInclude(doctor => doctor!.User)
            .Include(prescription => prescription.Patient)
            .ThenInclude(patient => patient!.User)
            .FirstOrDefaultAsync(prescription => prescription.Id == prescriptionId);
    }

    public Task<List<Prescription>> ListForPatientAsync(int patientId)
    {
        return DbSet
            .Include(prescription => prescription.Items)
            .Include(prescription => prescription.Doctor)
            .ThenInclude(doctor => doctor!.User)
            .Where(prescription => prescription.PatientId == patientId)
            .OrderByDescending(prescription => prescription.IssuedAt)
            .ToListAsync();
    }
}
