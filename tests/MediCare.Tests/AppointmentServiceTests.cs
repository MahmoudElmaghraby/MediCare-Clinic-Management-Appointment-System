using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Services;
using MediCare.Services.Factories;
using MediCare.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Tests;

/// <summary>
/// Booking tests (SCRUM-19). The doctor works Mondays 09:00-13:00 Cairo,
/// 30 minute slots. All times are built in Cairo time and converted to UTC.
/// </summary>
public class AppointmentServiceTests
{
    private const string PatientUserId = "patient-user";
    private const string DoctorUserId = "doctor-user";
    private const string OtherDoctorUserId = "other-doctor-user";

    [Fact]
    public async Task BookAsync_valid_booking_saves_pending()
    {
        var context = CreateContext();
        var service = CreateService(context);
        var start = NextMondayAt(10, 0);

        var appointment = await service.BookAsync(PatientUserId, 1, start);

        Assert.Equal(AppointmentStatus.Pending, appointment.Status);
        Assert.Equal(start, appointment.StartAt);
        Assert.Equal(start.AddMinutes(30), appointment.EndAt);
    }

    [Fact]
    public async Task BookAsync_rejects_overlapping_slot()
    {
        var context = CreateContext();
        var service = CreateService(context);
        var start = NextMondayAt(10, 0);
        await service.BookAsync(PatientUserId, 1, start);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.BookAsync(PatientUserId, 1, start.AddMinutes(15)));

        Assert.Contains("already booked", error.Message);
    }

    [Fact]
    public async Task BookAsync_rejects_outside_working_hours()
    {
        var context = CreateContext();
        var service = CreateService(context);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.BookAsync(PatientUserId, 1, NextMondayAt(8, 0)));

        Assert.Contains("working hours", error.Message);
    }

    [Fact]
    public async Task BookAsync_rejects_vacation_day()
    {
        var context = CreateContext();
        var service = CreateService(context);
        var monday = NextMondayDate();
        await context.DoctorVacations.AddAsync(new DoctorVacation
        {
            DoctorId = 1,
            StartDate = monday,
            EndDate = monday,
            Reason = "Holiday"
        });
        await context.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.BookAsync(PatientUserId, 1, NextMondayAt(10, 0)));

        Assert.Contains("vacation", error.Message);
    }

    [Fact]
    public async Task BookAsync_rejects_unapproved_doctor()
    {
        var context = CreateContext();
        var service = CreateService(context);
        var doctor = await context.Doctors.FindAsync(1);
        doctor!.IsApproved = false;
        await context.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.BookAsync(PatientUserId, 1, NextMondayAt(10, 0)));

        Assert.Contains("not available", error.Message);
    }

    [Fact]
    public async Task BookAsync_rejects_past_slot()
    {
        var context = CreateContext();
        var service = CreateService(context);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.BookAsync(PatientUserId, 1, DateTime.UtcNow.AddHours(-1)));

        Assert.Contains("future", error.Message);
    }

    [Theory]
    [InlineData(60, true)]
    [InlineData(119, true)]
    [InlineData(121, false)]
    [InlineData(180, false)]
    public async Task CancelAsync_enforces_the_2_hour_window(int minutesBeforeStart, bool shouldThrow)
    {
        var context = CreateContext();
        var service = CreateService(context);
        var appointment = SeedAppointment(context, DateTime.UtcNow.AddMinutes(minutesBeforeStart));

        if (shouldThrow)
        {
            var error = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.CancelAsync(appointment.Id, PatientUserId));
            Assert.Contains("2 hours", error.Message);
        }
        else
        {
            await service.CancelAsync(appointment.Id, PatientUserId);
            Assert.Equal(AppointmentStatus.Cancelled,
                (await context.Appointments.FindAsync(appointment.Id))!.Status);
        }
    }

    [Fact]
    public async Task CancelAsync_rejects_other_patient()
    {
        var context = CreateContext();
        var service = CreateService(context);
        var appointment = SeedAppointment(context, DateTime.UtcNow.AddDays(3));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.CancelAsync(appointment.Id, "someone-else"));
    }

    [Fact]
    public async Task RescheduleAsync_moves_the_appointment()
    {
        var context = CreateContext();
        var service = CreateService(context);
        var appointment = await service.BookAsync(PatientUserId, 1, NextMondayAt(10, 0));

        await service.RescheduleAsync(appointment.Id, PatientUserId, NextMondayAt(11, 0));

        var moved = await context.Appointments.FindAsync(appointment.Id);
        Assert.Equal(NextMondayAt(11, 0), moved!.StartAt);
        Assert.Equal(AppointmentStatus.Pending, moved.Status);
    }

    [Fact]
    public async Task ConfirmAsync_confirms_and_reject_cancels()
    {
        var context = CreateContext();
        var service = CreateService(context);
        var first = await service.BookAsync(PatientUserId, 1, NextMondayAt(10, 0));
        var second = await service.BookAsync(PatientUserId, 1, NextMondayAt(11, 0));

        await service.ConfirmAsync(first.Id, DoctorUserId);
        await service.RejectAsync(second.Id, DoctorUserId, "Not available");

        Assert.Equal(AppointmentStatus.Confirmed,
            (await context.Appointments.FindAsync(first.Id))!.Status);
        var rejected = await context.Appointments.FindAsync(second.Id);
        Assert.Equal(AppointmentStatus.Cancelled, rejected!.Status);
        Assert.Equal("Not available", rejected.CancellationReason);
    }

    [Fact]
    public async Task ConfirmAsync_rejects_other_doctor()
    {
        var context = CreateContext();
        var service = CreateService(context);
        var appointment = await service.BookAsync(PatientUserId, 1, NextMondayAt(10, 0));

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.ConfirmAsync(appointment.Id, OtherDoctorUserId));
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_lists_monday_slots_only()
    {
        var context = CreateContext();
        var service = CreateService(context);
        var monday = NextMondayDate();
        var from = CairoTime.ToUtc(monday.ToDateTime(new TimeOnly(0, 0)));
        var to = from.AddDays(2);

        var slots = await service.GetAvailableSlotsAsync(1, from, to);

        Assert.Equal(8, slots.Count);
        Assert.All(slots, slot => Assert.Equal(30, (slot.EndAt - slot.StartAt).TotalMinutes));
    }

    [Fact]
    public async Task GetAvailableSlotsAsync_excludes_booked_slot()
    {
        var context = CreateContext();
        var service = CreateService(context);
        await service.BookAsync(PatientUserId, 1, NextMondayAt(10, 0));
        var monday = NextMondayDate();
        var from = CairoTime.ToUtc(monday.ToDateTime(new TimeOnly(0, 0)));
        var to = from.AddDays(1);

        var slots = await service.GetAvailableSlotsAsync(1, from, to);

        Assert.Equal(7, slots.Count);
        Assert.DoesNotContain(slots, slot => slot.StartAt == NextMondayAt(10, 0));
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new ApplicationDbContext(options);

        context.Users.Add(new ApplicationUser
        {
            Id = PatientUserId, UserName = "patient@example.com",
            Email = "patient@example.com", FullName = "Pat Patient"
        });
        context.Users.Add(new ApplicationUser
        {
            Id = DoctorUserId, UserName = "doctor@example.com",
            Email = "doctor@example.com", FullName = "Dr. Doc"
        });
        context.Users.Add(new ApplicationUser
        {
            Id = OtherDoctorUserId, UserName = "other@example.com",
            Email = "other@example.com", FullName = "Dr. Other"
        });
        context.Patients.Add(new Patient { Id = 1, UserId = PatientUserId });
        context.Doctors.Add(new Doctor { Id = 1, UserId = DoctorUserId, IsApproved = true, IsActive = true });
        context.Doctors.Add(new Doctor { Id = 2, UserId = OtherDoctorUserId, IsApproved = true, IsActive = true });
        context.DoctorSchedules.Add(new DoctorSchedule
        {
            DoctorId = 1,
            DayOfWeek = DayOfWeek.Monday,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(13, 0),
            SlotDurationMinutes = 30
        });
        context.SaveChanges();
        return context;
    }

    private static AppointmentService CreateService(ApplicationDbContext context)
    {
        return new AppointmentService(new UnitOfWork(context), new AppointmentFactory());
    }

    private static DateOnly NextMondayDate()
    {
        var today = CairoTime.ToCairo(DateTime.UtcNow).Date;
        var days = ((int)DayOfWeek.Monday - (int)today.DayOfWeek + 7) % 7;
        if (days == 0)
        {
            days = 7;
        }

        return DateOnly.FromDateTime(today.AddDays(days));
    }

    private static DateTime NextMondayAt(int hour, int minute)
    {
        return CairoTime.ToUtc(NextMondayDate().ToDateTime(new TimeOnly(hour, minute)));
    }

    private static Appointment SeedAppointment(ApplicationDbContext context, DateTime startAt)
    {
        var appointment = new Appointment
        {
            DoctorId = 1,
            PatientId = 1,
            StartAt = startAt,
            EndAt = startAt.AddMinutes(30),
            Status = AppointmentStatus.Confirmed
        };
        context.Appointments.Add(appointment);
        context.SaveChanges();
        return appointment;
    }
}
