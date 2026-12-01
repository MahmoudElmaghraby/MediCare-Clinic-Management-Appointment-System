using MediCare.Services.Interfaces;

namespace MediCare.Web.ViewModels;

public class PrescriptionViewModel
{
    public int AppointmentId { get; set; }

    public string? Notes { get; set; }

    public List<PrescriptionItemInput> Items { get; set; } = new()
    {
        new PrescriptionItemInput("", "", "", "", null),
        new PrescriptionItemInput("", "", "", "", null),
        new PrescriptionItemInput("", "", "", "", null)
    };
}
