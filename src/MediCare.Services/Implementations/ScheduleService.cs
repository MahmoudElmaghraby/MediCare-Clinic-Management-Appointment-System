using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;

namespace MediCare.Services.Implementations;

/// <summary>
/// Doctor working hours and vacation days. Talks to the database only
/// through <see cref="IUnitOfWork"/>. Every call resolves the doctor from
/// the signed-in user, so a doctor can only manage their own schedule.
/// </summary>
public class ScheduleService : IScheduleService
{
    private const int DefaultSlotMinutes = 30;

    private readonly IUnitOfWork _unitOfWork;

    public ScheduleService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<DoctorSchedule>> ListSchedulesAsync(string doctorUserId)
    {
        var doctor = await GetDoctorAsync(doctorUserId);
        return await _unitOfWork.Schedules.ListForDoctorAsync(doctor.Id);
    }

    public async Task<DoctorSchedule> AddScheduleAsync(
        string doctorUserId,
        DayOfWeek day,
        TimeOnly startTime,
        TimeOnly endTime,
        int slotDurationMinutes)
    {
        var doctor = await GetDoctorAsync(doctorUserId);
        ValidateHours(startTime, endTime, slotDurationMinutes);

        var existing = await _unitOfWork.Schedules.GetForDayAsync(doctor.Id, day);
        if (existing.Any(e => e.StartTime < endTime && e.EndTime > startTime))
        {
            throw new InvalidOperationException("The new hours overlap existing hours for that day.");
        }

        var schedule = new DoctorSchedule
        {
            DoctorId = doctor.Id,
            DayOfWeek = day,
            StartTime = startTime,
            EndTime = endTime,
            SlotDurationMinutes = slotDurationMinutes
        };

        await _unitOfWork.Schedules.AddAsync(schedule);
        await _unitOfWork.SaveChangesAsync();
        return schedule;
    }

    public async Task UpdateScheduleAsync(
        string doctorUserId,
        int scheduleId,
        DayOfWeek day,
        TimeOnly startTime,
        TimeOnly endTime,
        int slotDurationMinutes)
    {
        var doctor = await GetDoctorAsync(doctorUserId);
        ValidateHours(startTime, endTime, slotDurationMinutes);

        var schedule = await _unitOfWork.Schedules.GetByIdAsync(scheduleId)
            ?? throw new InvalidOperationException("Schedule not found.");
        if (schedule.DoctorId != doctor.Id)
        {
            throw new UnauthorizedAccessException("Only the owning doctor can change these hours.");
        }

        var existing = await _unitOfWork.Schedules.GetForDayAsync(doctor.Id, day);
        if (existing.Any(e => e.Id != scheduleId && e.StartTime < endTime && e.EndTime > startTime))
        {
            throw new InvalidOperationException("The new hours overlap existing hours for that day.");
        }

        schedule.DayOfWeek = day;
        schedule.StartTime = startTime;
        schedule.EndTime = endTime;
        schedule.SlotDurationMinutes = slotDurationMinutes;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteScheduleAsync(string doctorUserId, int scheduleId)
    {
        var doctor = await GetDoctorAsync(doctorUserId);
        var schedule = await _unitOfWork.Schedules.GetByIdAsync(scheduleId)
            ?? throw new InvalidOperationException("Schedule not found.");
        if (schedule.DoctorId != doctor.Id)
        {
            throw new UnauthorizedAccessException("Only the owning doctor can change these hours.");
        }

        _unitOfWork.Schedules.Remove(schedule);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<List<DoctorVacation>> ListVacationsAsync(string doctorUserId)
    {
        var doctor = await GetDoctorAsync(doctorUserId);
        return await _unitOfWork.Vacations.ListForDoctorAsync(doctor.Id);
    }

    public async Task<DoctorVacation> AddVacationAsync(
        string doctorUserId,
        DateOnly startDate,
        DateOnly endDate,
        string? reason = null)
    {
        var doctor = await GetDoctorAsync(doctorUserId);

        if (endDate < startDate)
        {
            throw new ArgumentException("The vacation end date must be on or after the start date.");
        }

        var existing = await _unitOfWork.Vacations.ListForDoctorAsync(doctor.Id);
        if (existing.Any(v => v.StartDate <= endDate && v.EndDate >= startDate))
        {
            throw new InvalidOperationException("The vacation overlaps an existing vacation.");
        }

        var vacation = new DoctorVacation
        {
            DoctorId = doctor.Id,
            StartDate = startDate,
            EndDate = endDate,
            Reason = reason
        };

        await _unitOfWork.Vacations.AddAsync(vacation);
        await _unitOfWork.SaveChangesAsync();
        return vacation;
    }

    public async Task DeleteVacationAsync(string doctorUserId, int vacationId)
    {
        var doctor = await GetDoctorAsync(doctorUserId);
        var vacation = await _unitOfWork.Vacations.GetByIdAsync(vacationId)
            ?? throw new InvalidOperationException("Vacation not found.");
        if (vacation.DoctorId != doctor.Id)
        {
            throw new UnauthorizedAccessException("Only the owning doctor can change these vacations.");
        }

        _unitOfWork.Vacations.Remove(vacation);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> IsDoctorAvailable(int doctorId, DateTime dateTimeUtc)
    {
        var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
        if (doctor is null || !doctor.IsApproved || !doctor.IsActive)
        {
            return false;
        }

        var local = CairoTime.ToCairo(dateTimeUtc);
        if (await _unitOfWork.Vacations.IsOnVacationAsync(doctorId, DateOnly.FromDateTime(local)))
        {
            return false;
        }

        var entries = await _unitOfWork.Schedules.GetForDayAsync(doctorId, local.DayOfWeek);
        var start = TimeOnly.FromDateTime(local);
        var entry = entries.FirstOrDefault(e =>
            e.StartTime <= start && e.EndTime >= start.AddMinutes(e.SlotDurationMinutes));
        if (entry is null)
        {
            return false;
        }

        var overlapping = await _unitOfWork.Appointments.FindOverlappingAsync(
            doctorId, dateTimeUtc, dateTimeUtc.AddMinutes(entry.SlotDurationMinutes));
        return overlapping.Count == 0;
    }

    private async Task<Doctor> GetDoctorAsync(string doctorUserId)
    {
        return await _unitOfWork.Doctors.GetByUserIdAsync(doctorUserId)
            ?? throw new InvalidOperationException("Doctor profile not found.");
    }

    private static void ValidateHours(TimeOnly startTime, TimeOnly endTime, int slotDurationMinutes)
    {
        if (endTime <= startTime)
        {
            throw new ArgumentException("The end time must be after the start time.");
        }

        if (slotDurationMinutes <= 0)
        {
            throw new ArgumentException("The slot duration must be positive.");
        }
    }
}
