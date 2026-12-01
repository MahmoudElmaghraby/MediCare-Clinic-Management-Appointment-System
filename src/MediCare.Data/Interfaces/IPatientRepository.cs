using MediCare.Data.Entities;

namespace MediCare.Data.Interfaces;

/// <summary>
/// Patient queries that do not belong on the generic repository.
/// </summary>
public interface IPatientRepository : IRepository<Patient>
{
    Task<Patient?> GetByUserIdAsync(string userId);

    Task<List<Patient>> ListAllAsync();
}
