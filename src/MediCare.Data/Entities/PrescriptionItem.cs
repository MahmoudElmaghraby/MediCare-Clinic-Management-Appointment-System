namespace MediCare.Data.Entities;

/// <summary>
/// One medication line on a prescription.
/// </summary>
public class PrescriptionItem : BaseEntity
{
    public int PrescriptionId { get; set; }

    public Prescription? Prescription { get; set; }

    public string MedicationName { get; set; } = string.Empty;

    public string Dosage { get; set; } = string.Empty;

    public string Frequency { get; set; } = string.Empty;

    public string Duration { get; set; } = string.Empty;

    public string? Instructions { get; set; }
}
