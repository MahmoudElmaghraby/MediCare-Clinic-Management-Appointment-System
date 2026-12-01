using MediCare.Data.Entities;

namespace MediCare.Web.ViewModels;

public class DoctorFilterViewModel
{
    public int? SpecializationId { get; set; }

    public string? Location { get; set; }

    public DayOfWeek? AvailabilityDay { get; set; }

    public List<Specialization> Specializations { get; set; } = new();

    public List<Doctor> Doctors { get; set; } = new();
}
