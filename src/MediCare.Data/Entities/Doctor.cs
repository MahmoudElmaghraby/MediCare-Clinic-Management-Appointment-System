namespace MediCare.Data.Entities;

/// <summary>
/// A doctor profile. One per ApplicationUser. A doctor only appears in
/// listings, receives bookings, or uses the doctor dashboard after an
/// admin sets IsApproved.
/// </summary>
public class Doctor : BaseEntity
{
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public int? SpecializationId { get; set; }

    public Specialization? Specialization { get; set; }

    public string? Bio { get; set; }

    public string? Location { get; set; }

    public string? PhotoPath { get; set; }

    public decimal? ConsultationFee { get; set; }

    public bool IsApproved { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<DoctorSchedule> Schedules { get; set; } = new List<DoctorSchedule>();

    public ICollection<DoctorVacation> Vacations { get; set; } = new List<DoctorVacation>();

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
