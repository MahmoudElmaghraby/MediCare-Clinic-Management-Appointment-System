using MediCare.Data.Entities;
using MediCare.Services.Factories;

namespace MediCare.Tests;

/// <summary>
/// Appointment factory tests: new appointments are Pending and the end
/// time is the start plus the slot length.
/// </summary>
public class AppointmentFactoryTests
{
    [Fact]
    public void Create_defaults_to_pending_and_computes_end_time()
    {
        var factory = new AppointmentFactory();
        var start = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

        var appointment = factory.Create(doctorId: 1, patientId: 2, start, slotDurationMinutes: 30);

        Assert.Equal(AppointmentStatus.Pending, appointment.Status);
        Assert.Equal(start, appointment.StartAt);
        Assert.Equal(start.AddMinutes(30), appointment.EndAt);
        Assert.Equal(1, appointment.DoctorId);
        Assert.Equal(2, appointment.PatientId);
    }

    [Fact]
    public void Create_rejects_non_positive_slot_duration()
    {
        var factory = new AppointmentFactory();
        var start = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

        Assert.Throws<ArgumentException>(() => factory.Create(1, 2, start, slotDurationMinutes: 0));
    }
}
