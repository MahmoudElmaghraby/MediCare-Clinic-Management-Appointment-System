namespace MediCare.Data.Entities;

/// <summary>
/// Days a doctor is away. EndDate must be on or after StartDate.
/// </summary>
public class DoctorVacation : BaseEntity
{
    public int DoctorId { get; set; }

    public Doctor? Doctor { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string? Reason { get; set; }
}
