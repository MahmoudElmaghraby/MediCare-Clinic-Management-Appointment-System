using MediCare.Data.Entities;

namespace MediCare.Data.Interfaces;

/// <summary>
/// Doctor queries that do not belong on the generic repository.
/// </summary>
public interface IDoctorRepository : IRepository<Doctor>
{
    Task<Doctor?> GetByUserIdAsync(string userId);

    Task<List<Doctor>> ListApprovedAsync();

    Task<List<Doctor>> ListAllAsync();
}
