using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Services.Implementations;
using MediCare.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Tests;

/// <summary>
/// Prescription tests (SCRUM-22): one prescription per visit, newest first.
/// </summary>
public class PrescriptionServiceTests
{
    private const string DoctorUserId = "doctor-user";
    private const string PatientUserId = "patient-user";

    [Fact]
    public async Task CreateAsync_issues_prescription_with_items()
    {
        var context = CreateContext();
        var service = new PrescriptionService(new UnitOfWork(context));
        var appointment = SeedAppointment(context, AppointmentStatus.Confirmed);

        var prescription = await service.CreateAsync(
            DoctorUserId,
            appointment.Id,
            "Take with food",
            new List<PrescriptionItemInput>
            {
                new("Paracetamol", "500mg", "Twice daily", "5 days", "After meals"),
                new("Vitamin C", "1000mg", "Once daily", "7 days", null)
            });

        Assert.Equal(2, prescription.Items.Count);
        var loaded = await service.GetByAppointmentIdAsync(appointment.Id);
        Assert.NotNull(loaded);
        Assert.Equal(2, loaded!.Items.Count);
    }

    [Fact]
    public async Task CreateAsync_rejects_empty_items_and_duplicates()
    {
        var context = CreateContext();
        var service = new PrescriptionService(new UnitOfWork(context));
        var appointment = SeedAppointment(context, AppointmentStatus.Confirmed);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(DoctorUserId, appointment.Id, null, new()));

        await service.CreateAsync(
            DoctorUserId,
            appointment.Id,
            null,
            new List<PrescriptionItemInput> { new("Aspirin", "100mg", "Daily", "3 days", null) });

        var duplicate = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(
                DoctorUserId,
                appointment.Id,
                null,
                new List<PrescriptionItemInput> { new("Aspirin", "100mg", "Daily", "3 days", null) }));
        Assert.Contains("already has a prescription", duplicate.Message);
    }

    [Fact]
    public async Task ListForPatientUserAsync_lists_newest_first()
    {
        var context = CreateContext();
        var service = new PrescriptionService(new UnitOfWork(context));
        var first = SeedAppointment(context, AppointmentStatus.Completed, daysAgo: 5);
        var second = SeedAppointment(context, AppointmentStatus.Completed, daysAgo: 1);

        await service.CreateAsync(DoctorUserId, first.Id, null,
            new List<PrescriptionItemInput> { new("Old", "1", "Daily", "1 day", null) });
        await service.CreateAsync(DoctorUserId, second.Id, null,
            new List<PrescriptionItemInput> { new("New", "1", "Daily", "1 day", null) });

        var listed = await service.ListForPatientUserAsync(PatientUserId);

        Assert.Equal(2, listed.Count);
        Assert.Equal("New", listed[0].Items.First().MedicationName);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new ApplicationDbContext(options);

        context.Users.Add(new ApplicationUser
        {
            Id = PatientUserId, UserName = "p@x.com", Email = "p@x.com", FullName = "Pat"
        });
        context.Users.Add(new ApplicationUser
        {
            Id = DoctorUserId, UserName = "d@x.com", Email = "d@x.com", FullName = "Dr. Doc"
        });
        context.Patients.Add(new Patient { Id = 1, UserId = PatientUserId });
        context.Doctors.Add(new Doctor { Id = 1, UserId = DoctorUserId, IsApproved = true });
        context.SaveChanges();
        return context;
    }

    private static Appointment SeedAppointment(
        ApplicationDbContext context, AppointmentStatus status, int daysAgo = 1)
    {
        var appointment = new Appointment
        {
            DoctorId = 1,
            PatientId = 1,
            StartAt = DateTime.UtcNow.AddDays(-daysAgo),
            EndAt = DateTime.UtcNow.AddDays(-daysAgo).AddMinutes(30),
            Status = status
        };
        context.Appointments.Add(appointment);
        context.SaveChanges();
        return appointment;
    }
}
