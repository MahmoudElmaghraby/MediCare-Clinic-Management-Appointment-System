using MediCare.Data.Entities;

namespace MediCare.Services.Interfaces;

/// <summary>
/// Doctor working hours, vacation days, and availability.
/// </summary>
public interface IScheduleService
{
    Task<List<DoctorSchedule>> ListSchedulesAsync(string doctorUserId);

    Task<DoctorSchedule> AddScheduleAsync(
        string doctorUserId,
        DayOfWeek day,
        TimeOnly startTime,
        TimeOnly endTime,
        int slotDurationMinutes);

    Task UpdateScheduleAsync(
        string doctorUserId,
        int scheduleId,
        DayOfWeek day,
        TimeOnly startTime,
        TimeOnly endTime,
        int slotDurationMinutes);

    Task DeleteScheduleAsync(string doctorUserId, int scheduleId);

    Task<List<DoctorVacation>> ListVacationsAsync(string doctorUserId);

    Task<DoctorVacation> AddVacationAsync(
        string doctorUserId,
        DateOnly startDate,
        DateOnly endDate,
        string? reason = null);

    Task DeleteVacationAsync(string doctorUserId, int vacationId);

    Task<bool> IsDoctorAvailable(int doctorId, DateTime dateTimeUtc);
}
