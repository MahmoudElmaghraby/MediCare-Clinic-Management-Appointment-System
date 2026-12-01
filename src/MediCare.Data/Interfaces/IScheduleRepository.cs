using MediCare.Data.Entities;

namespace MediCare.Data.Interfaces;

/// <summary>
/// Doctor working-hours queries that do not belong on the generic repository.
/// </summary>
public interface IScheduleRepository : IRepository<DoctorSchedule>
{
    Task<List<DoctorSchedule>> ListForDoctorAsync(int doctorId);

    Task<List<DoctorSchedule>> GetForDayAsync(int doctorId, DayOfWeek day);
}
