namespace MediCare.Data.Entities;

/// <summary>
/// Settings for the single clinic. Exactly one row is seeded.
/// </summary>
public class ClinicSettings : BaseEntity
{
    public string Name { get; set; } = "MediCare Clinic";

    public string? Address { get; set; }

    public int DefaultSlotLengthMinutes { get; set; } = 30;

    public string? Phone { get; set; }

    public string? Email { get; set; }
}
