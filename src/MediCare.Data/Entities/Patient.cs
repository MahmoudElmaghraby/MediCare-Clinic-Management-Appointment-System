namespace MediCare.Data.Entities;

/// <summary>
/// A patient profile. One per ApplicationUser.
/// </summary>
public class Patient : BaseEntity
{
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser? User { get; set; }

    public string? Address { get; set; }

    public string? Gender { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();

    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
}
