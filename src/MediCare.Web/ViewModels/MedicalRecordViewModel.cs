using System.ComponentModel.DataAnnotations;

namespace MediCare.Web.ViewModels;

public class MedicalRecordViewModel
{
    public int AppointmentId { get; set; }

    [Required]
    [Display(Name = "Diagnosis")]
    public string Diagnosis { get; set; } = string.Empty;

    public string? Symptoms { get; set; }

    public string? Treatment { get; set; }

    public string? Notes { get; set; }
}
