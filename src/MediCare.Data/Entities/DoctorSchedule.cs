namespace MediCare.Data.Entities;

/// <summary>
/// Weekly working hours for one doctor. EndTime must be after StartTime,
/// and entries for the same doctor and day must not overlap.
/// </summary>
public class DoctorSchedule : BaseEntity
{
    public int DoctorId { get; set; }

    public Doctor? Doctor { get; set; }

    public DayOfWeek DayOfWeek { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int SlotDurationMinutes { get; set; }
}
