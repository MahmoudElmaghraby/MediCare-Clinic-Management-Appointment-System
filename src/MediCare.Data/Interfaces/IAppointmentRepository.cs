using MediCare.Data.Entities;

namespace MediCare.Data.Interfaces;

/// <summary>
/// Appointment queries that do not belong on the generic repository.
/// </summary>
public interface IAppointmentRepository : IRepository<Appointment>
{
    Task<List<Appointment>> FindOverlappingAsync(int doctorId, DateTime start, DateTime end);

    Task<List<Appointment>> ListForDoctorAsync(int doctorId);

    Task<List<Appointment>> ListForPatientAsync(int patientId);

    Task<List<Appointment>> ListAllAsync();
}
