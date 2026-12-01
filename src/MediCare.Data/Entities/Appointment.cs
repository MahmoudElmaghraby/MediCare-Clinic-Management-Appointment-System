namespace MediCare.Data.Entities;

/// <summary>
/// One booked visit. Times are stored in UTC; business rules (the 2 hour
/// cancel window, "today") are evaluated in Africa/Cairo by the service.
/// </summary>
public class Appointment : BaseEntity
{
    public int DoctorId { get; set; }

    public Doctor? Doctor { get; set; }

    public int PatientId { get; set; }

    public Patient? Patient { get; set; }

    public DateTime StartAt { get; set; }

    public DateTime EndAt { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

    public string? Notes { get; set; }

    public DateTime? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public decimal? CashFee { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public MedicalRecord? MedicalRecord { get; set; }

    public Prescription? Prescription { get; set; }
}
