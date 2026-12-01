using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

/// <summary>
/// Doctor vacation repository.
/// </summary>
public class VacationRepository : Repository<DoctorVacation>, IVacationRepository
{
    public VacationRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public Task<List<DoctorVacation>> ListForDoctorAsync(int doctorId)
    {
        return DbSet
            .Where(vacation => vacation.DoctorId == doctorId)
            .OrderBy(vacation => vacation.StartDate)
            .ToListAsync();
    }

    public async Task<bool> IsOnVacationAsync(int doctorId, DateOnly date)
    {
        return await DbSet.AnyAsync(vacation => vacation.DoctorId == doctorId
            && vacation.StartDate <= date
            && vacation.EndDate >= date);
    }
}
