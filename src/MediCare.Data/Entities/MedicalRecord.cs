namespace MediCare.Data.Entities;

/// <summary>
/// The visit record for one appointment. At most one per appointment.
/// </summary>
public class MedicalRecord : BaseEntity
{
    public int AppointmentId { get; set; }

    public Appointment? Appointment { get; set; }

    public int DoctorId { get; set; }

    public Doctor? Doctor { get; set; }

    public int PatientId { get; set; }

    public Patient? Patient { get; set; }

    public string Diagnosis { get; set; } = string.Empty;

    public string? Symptoms { get; set; }

    public string? Treatment { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MedicalFile> Files { get; set; } = new List<MedicalFile>();
}
