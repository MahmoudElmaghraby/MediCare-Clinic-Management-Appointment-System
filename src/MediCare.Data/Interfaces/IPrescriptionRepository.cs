using MediCare.Data.Entities;

namespace MediCare.Data.Interfaces;

/// <summary>
/// Prescription queries that do not belong on the generic repository.
/// </summary>
public interface IPrescriptionRepository : IRepository<Prescription>
{
    Task<Prescription?> GetByAppointmentIdAsync(int appointmentId);

    Task<Prescription?> GetWithItemsAsync(int prescriptionId);

    Task<List<Prescription>> ListForPatientAsync(int patientId);
}
