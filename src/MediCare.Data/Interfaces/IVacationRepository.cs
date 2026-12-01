using MediCare.Data.Entities;

namespace MediCare.Data.Interfaces;

/// <summary>
/// Doctor vacation queries that do not belong on the generic repository.
/// </summary>
public interface IVacationRepository : IRepository<DoctorVacation>
{
    Task<List<DoctorVacation>> ListForDoctorAsync(int doctorId);

    Task<bool> IsOnVacationAsync(int doctorId, DateOnly date);
}
