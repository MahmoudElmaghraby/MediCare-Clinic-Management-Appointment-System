using MediCare.Data.Entities;

namespace MediCare.Web.ViewModels;

public class HomeViewModel
{
    public List<Doctor> FeaturedDoctors { get; set; } = new();

    public List<Specialization> Specializations { get; set; } = new();

    public int DoctorCount { get; set; }

    public int SpecializationCount { get; set; }
}
