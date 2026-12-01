using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Data.Repositories;

/// <summary>
/// Doctor working-hours repository.
/// </summary>
public class ScheduleRepository : Repository<DoctorSchedule>, IScheduleRepository
{
    public ScheduleRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public Task<List<DoctorSchedule>> ListForDoctorAsync(int doctorId)
    {
        return DbSet
            .Where(schedule => schedule.DoctorId == doctorId)
            .OrderBy(schedule => schedule.DayOfWeek)
            .ThenBy(schedule => schedule.StartTime)
            .ToListAsync();
    }

    public Task<List<DoctorSchedule>> GetForDayAsync(int doctorId, DayOfWeek day)
    {
        return DbSet
            .Where(schedule => schedule.DoctorId == doctorId && schedule.DayOfWeek == day)
            .OrderBy(schedule => schedule.StartTime)
            .ToListAsync();
    }
}
