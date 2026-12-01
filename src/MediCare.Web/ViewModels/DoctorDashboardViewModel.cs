using MediCare.Data.Entities;

namespace MediCare.Web.ViewModels;

public class DoctorDashboardViewModel
{
    public DateTime Date { get; set; }

    public List<Appointment> Appointments { get; set; } = new();

    public List<Appointment> WeekAppointments { get; set; } = new();
}
