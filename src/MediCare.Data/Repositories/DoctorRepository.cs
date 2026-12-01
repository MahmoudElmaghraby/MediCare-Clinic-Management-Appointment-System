using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

/// <summary>
/// Doctor repository. Add methods here when a query is specific to this table.
/// </summary>
public class DoctorRepository : Repository<Doctor>, IDoctorRepository
{
    public DoctorRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public Task<Doctor?> GetByUserIdAsync(string userId)
    {
        return DbSet
            .Include(doctor => doctor.Specialization)
            .Include(doctor => doctor.User)
            .FirstOrDefaultAsync(doctor => doctor.UserId == userId);
    }

    public Task<List<Doctor>> ListApprovedAsync()
    {
        return DbSet
            .Include(doctor => doctor.Specialization)
            .Include(doctor => doctor.User)
            .Where(doctor => doctor.IsApproved && doctor.IsActive)
            .OrderBy(doctor => doctor.User!.FullName)
            .ToListAsync();
    }

    public Task<List<Doctor>> ListAllAsync()
    {
        return DbSet
            .Include(doctor => doctor.Specialization)
            .Include(doctor => doctor.User)
            .OrderBy(doctor => doctor.User!.FullName)
            .ToListAsync();
    }
}
