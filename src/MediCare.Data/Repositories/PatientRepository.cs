using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

/// <summary>
/// Patient repository. Add methods here when a query is specific to this table.
/// </summary>
public class PatientRepository : Repository<Patient>, IPatientRepository
{
    public PatientRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public Task<Patient?> GetByUserIdAsync(string userId)
    {
        return DbSet
            .Include(patient => patient.User)
            .FirstOrDefaultAsync(patient => patient.UserId == userId);
    }

    public Task<List<Patient>> ListAllAsync()
    {
        return DbSet
            .Include(patient => patient.User)
            .OrderBy(patient => patient.User!.FullName)
            .ToListAsync();
    }
}
