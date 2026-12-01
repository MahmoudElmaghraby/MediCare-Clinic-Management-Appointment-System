using MediCare.Data.Entities;

namespace MediCare.Data.Interfaces;

/// <summary>
/// Medical record queries that do not belong on the generic repository.
/// </summary>
public interface IMedicalRecordRepository : IRepository<MedicalRecord>
{
    Task<MedicalRecord?> GetByAppointmentIdAsync(int appointmentId);

    Task<List<MedicalRecord>> ListForPatientAsync(int patientId);
}
