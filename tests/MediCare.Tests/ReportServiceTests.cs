using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Tests;

/// <summary>
/// Report counts: per doctor, per specialization, monthly trend,
/// cancellations, and new patients per month.
/// </summary>
public class ReportServiceTests
{
    [Fact]
    public async Task AppointmentsPerDoctor_counts_only_that_doctor()
    {
        await using var context = CreateContext();
        var cardiology = AddSpecialization(context, "Cardiology");
        var dermatology = AddSpecialization(context, "Dermatology");
        var drHeart = SeedDoctor(context, "Dr. Heart", cardiology.Id);
        var drSkin = SeedDoctor(context, "Dr. Skin", dermatology.Id);
        var patient = SeedPatient(context);
        var now = new DateTime(2026, 11, 15, 10, 0, 0, DateTimeKind.Utc);
        SeedAppointment(context, drHeart, patient, now, AppointmentStatus.Confirmed);
        SeedAppointment(context, drHeart, patient, now.AddDays(1), AppointmentStatus.Completed);
        SeedAppointment(context, drSkin, patient, now, AppointmentStatus.Pending);
        SeedAppointment(context, drSkin, patient, now.AddDays(1), AppointmentStatus.Cancelled);
        var reports = new ReportService(new UnitOfWork(context));

        var perDoctor = await reports.AppointmentsPerDoctorAsync();
        var bySpecialization = await reports.AppointmentsBySpecializationAsync();
        var trend = await reports.MonthlyTrendAsync();
        var cancellations = await reports.CancellationCountAsync();

        Assert.Equal(2, perDoctor.First(p => p.Label == "Dr. Heart").Count);
        Assert.Equal(2, perDoctor.First(p => p.Label == "Dr. Skin").Count);
        Assert.Equal(2, bySpecialization.First(p => p.Label == "Cardiology").Count);
        Assert.Equal(2, bySpecialization.First(p => p.Label == "Dermatology").Count);
        Assert.Single(trend);
        Assert.Equal("2026-11", trend[0].Month);
        Assert.Equal(4, trend[0].Count);
        Assert.Equal(1, cancellations);
    }

    [Fact]
    public async Task NewPatientsPerMonth_groups_by_created_month()
    {
        await using var context = CreateContext();
        SeedPatient(context, createdAt: new DateTime(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc));
        SeedPatient(context, createdAt: new DateTime(2026, 10, 20, 0, 0, 0, DateTimeKind.Utc));
        SeedPatient(context, createdAt: new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc));
        var reports = new ReportService(new UnitOfWork(context));

        var points = await reports.NewPatientsPerMonthAsync();

        Assert.Equal(2, points.First(p => p.Month == "2026-10").Count);
        Assert.Equal(1, points.First(p => p.Month == "2026-11").Count);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static Specialization AddSpecialization(ApplicationDbContext context, string name)
    {
        var specialization = new Specialization { Name = name };
        context.Specializations.Add(specialization);
        context.SaveChanges();
        return specialization;
    }

    private static Doctor SeedDoctor(ApplicationDbContext context, string name, int specializationId)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = name.Replace(" ", "").ToLowerInvariant() + "@example.com",
            Email = name.Replace(" ", "").ToLowerInvariant() + "@example.com",
            FullName = name
        };
        context.Users.Add(user);
        var doctor = new Doctor
        {
            UserId = user.Id,
            SpecializationId = specializationId,
            IsApproved = true,
            IsActive = true
        };
        context.Doctors.Add(doctor);
        context.SaveChanges();
        return doctor;
    }

    private static Patient SeedPatient(
        ApplicationDbContext context,
        DateTime? createdAt = null)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = Guid.NewGuid() + "@example.com",
            Email = Guid.NewGuid() + "@example.com",
            FullName = "Pat Patient",
            CreatedAt = createdAt ?? DateTime.UtcNow
        };
        context.Users.Add(user);
        var patient = new Patient { UserId = user.Id, IsActive = true };
        context.Patients.Add(patient);
        context.SaveChanges();
        return patient;
    }

    private static void SeedAppointment(
        ApplicationDbContext context,
        Doctor doctor,
        Patient patient,
        DateTime start,
        AppointmentStatus status)
    {
        context.Appointments.Add(new Appointment
        {
            DoctorId = doctor.Id,
            PatientId = patient.Id,
            StartAt = start,
            EndAt = start.AddMinutes(30),
            Status = status
        });
        context.SaveChanges();
    }
}
