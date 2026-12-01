using MediCare.Data.Entities;

namespace MediCare.Web.ViewModels;

public class DoctorScheduleViewModel
{
    public List<DoctorSchedule> Schedules { get; set; } = new();

    public List<DoctorVacation> Vacations { get; set; } = new();
}
