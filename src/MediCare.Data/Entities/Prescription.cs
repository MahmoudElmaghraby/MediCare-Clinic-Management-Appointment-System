namespace MediCare.Data.Entities;

/// <summary>
/// A prescription issued for one visit, with its medication lines.
/// </summary>
public class Prescription : BaseEntity
{
    public int AppointmentId { get; set; }

    public Appointment? Appointment { get; set; }

    public int PatientId { get; set; }

    public Patient? Patient { get; set; }

    public int DoctorId { get; set; }

    public Doctor? Doctor { get; set; }

    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    public string? Notes { get; set; }

    public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
}
