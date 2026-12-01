using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Services.Implementations;
using MediCare.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Tests;

/// <summary>
/// Admin use cases: doctor approval changes what patients can book,
/// patient deactivation, settings, and the filtered, paged appointment list.
/// </summary>
public class AdminServiceTests
{
    [Fact]
    public async Task ApproveDoctor_makes_doctor_bookable()
    {
        await using var context = CreateContext();
        var doctor = SeedDoctor(context, approved: false, name: "Dr. Pending");
        var admin = new AdminService(new UnitOfWork(context));
        var doctors = new DoctorService(new UnitOfWork(context));

        await admin.ApproveDoctorAsync(doctor.Id);

        var listed = await doctors.ListApprovedAsync();
        Assert.Single(listed);
        Assert.Equal("Dr. Pending", listed[0].User!.FullName);
    }

    [Fact]
    public async Task RejectDoctor_removes_doctor_from_listing()
    {
        await using var context = CreateContext();
        var doctor = SeedDoctor(context, approved: true, name: "Dr. Approved");
        var admin = new AdminService(new UnitOfWork(context));
        var doctors = new DoctorService(new UnitOfWork(context));

        await admin.RejectDoctorAsync(doctor.Id);

        Assert.Empty(await doctors.ListApprovedAsync());
    }

    [Fact]
    public async Task ListPatients_searches_by_name_and_email()
    {
        await using var context = CreateContext();
        SeedPatient(context, "Sara Ahmed", "sara@example.com");
        SeedPatient(context, "Omar Ali", "omar@example.com");
        var admin = new AdminService(new UnitOfWork(context));

        var byName = await admin.ListPatientsAsync("sara");
        var byEmail = await admin.ListPatientsAsync("omar@example.com");
        var all = await admin.ListPatientsAsync();

        Assert.Single(byName);
        Assert.Single(byEmail);
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task SetPatientActive_deactivates_patient()
    {
        await using var context = CreateContext();
        var patient = SeedPatient(context, "Sara Ahmed", "sara@example.com");
        var admin = new AdminService(new UnitOfWork(context));

        await admin.SetPatientActiveAsync(patient.Id, false);

        var patients = await admin.ListPatientsAsync();
        Assert.False(patients[0].IsActive);
    }

    [Fact]
    public async Task ListAppointments_filters_and_pages()
    {
        await using var context = CreateContext();
        var doctor = SeedDoctor(context, approved: true, name: "Dr. One");
        var patient = SeedPatient(context, "Pat One", "pat@example.com");
        var now = DateTime.UtcNow;
        SeedAppointment(context, doctor, patient, now.AddDays(1), AppointmentStatus.Pending);
        SeedAppointment(context, doctor, patient, now.AddDays(2), AppointmentStatus.Confirmed);
        SeedAppointment(context, doctor, patient, now.AddDays(3), AppointmentStatus.Cancelled);
        var admin = new AdminService(new UnitOfWork(context));

        var confirmed = await admin.ListAppointmentsAsync(
            new AdminAppointmentFilter(null, AppointmentStatus.Confirmed, null, null));
        var page1 = await admin.ListAppointmentsAsync(
            new AdminAppointmentFilter(null, null, null, null, Page: 1, PageSize: 2));
        var page2 = await admin.ListAppointmentsAsync(
            new AdminAppointmentFilter(null, null, null, null, Page: 2, PageSize: 2));

        Assert.Single(confirmed.Items);
        Assert.Equal(3, page1.TotalCount);
        Assert.Equal(2, page1.Items.Count);
        Assert.Single(page2.Items);
    }

    [Fact]
    public async Task UpdateClinicSettings_rejects_blank_name()
    {
        await using var context = CreateContext();
        var admin = new AdminService(new UnitOfWork(context));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            admin.UpdateClinicSettingsAsync(new ClinicSettings { Name = "  " }));
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static Doctor SeedDoctor(ApplicationDbContext context, bool approved, string name)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = name.Replace(" ", "").ToLowerInvariant() + "@example.com",
            Email = name.Replace(" ", "").ToLowerInvariant() + "@example.com",
            FullName = name
        };
        context.Users.Add(user);
        var doctor = new Doctor { UserId = user.Id, IsApproved = approved, IsActive = true };
        context.Doctors.Add(doctor);
        context.SaveChanges();
        return doctor;
    }

    private static Patient SeedPatient(ApplicationDbContext context, string name, string email)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = email,
            Email = email,
            FullName = name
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
