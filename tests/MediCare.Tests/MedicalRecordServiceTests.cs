using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Tests;

/// <summary>
/// Medical record tests (SCRUM-21): only the treating doctor writes a
/// record for a confirmed visit; files are validated; patients only see
/// their own records.
/// </summary>
public class MedicalRecordServiceTests
{
    private const string DoctorUserId = "doctor-user";
    private const string OtherDoctorUserId = "other-doctor-user";
    private const string PatientUserId = "patient-user";
    private const string OtherPatientUserId = "other-patient-user";

    [Fact]
    public async Task CreateAsync_writes_record_for_confirmed_visit()
    {
        var context = CreateContext();
        var service = new MedicalRecordService(new UnitOfWork(context));
        var appointment = SeedAppointment(context, AppointmentStatus.Confirmed);

        var record = await service.CreateAsync(
            DoctorUserId, appointment.Id, "Flu", "Fever", "Rest", null);

        Assert.Equal("Flu", record.Diagnosis);
        Assert.Equal(appointment.Id, record.AppointmentId);
    }

    [Fact]
    public async Task CreateAsync_rejects_pending_visit()
    {
        var context = CreateContext();
        var service = new MedicalRecordService(new UnitOfWork(context));
        var appointment = SeedAppointment(context, AppointmentStatus.Pending);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(DoctorUserId, appointment.Id, "Flu", null, null, null));

        Assert.Contains("confirmed or completed", error.Message);
    }

    [Fact]
    public async Task CreateAsync_rejects_other_doctor()
    {
        var context = CreateContext();
        var service = new MedicalRecordService(new UnitOfWork(context));
        var appointment = SeedAppointment(context, AppointmentStatus.Confirmed);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.CreateAsync(OtherDoctorUserId, appointment.Id, "Flu", null, null, null));
    }

    [Fact]
    public async Task AddFileAsync_rejects_bad_type_and_oversize()
    {
        var context = CreateContext();
        var service = new MedicalRecordService(new UnitOfWork(context));
        var appointment = SeedAppointment(context, AppointmentStatus.Confirmed);
        var record = await service.CreateAsync(
            DoctorUserId, appointment.Id, "Flu", null, null, null);

        var badType = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AddFileAsync(DoctorUserId, record.Id, "virus.exe",
                "application/octet-stream", 100, "/tmp/virus.exe"));
        Assert.Contains("Only PDF", badType.Message);

        var tooBig = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AddFileAsync(DoctorUserId, record.Id, "big.pdf",
                "application/pdf", 11 * 1024 * 1024, "/tmp/big.pdf"));
        Assert.Contains("10 MB", tooBig.Message);

        Assert.Empty(await context.MedicalFiles.ToListAsync());
    }

    [Fact]
    public async Task AddFileAsync_accepts_pdf_and_get_for_patient_enforces_ownership()
    {
        var context = CreateContext();
        var service = new MedicalRecordService(new UnitOfWork(context));
        var appointment = SeedAppointment(context, AppointmentStatus.Confirmed);
        var record = await service.CreateAsync(
            DoctorUserId, appointment.Id, "Flu", null, null, null);

        var file = await service.AddFileAsync(
            DoctorUserId, record.Id, "xray.pdf", "application/pdf", 1024, "/tmp/xray.pdf");

        Assert.Equal("xray.pdf", file.OriginalFileName);
        Assert.NotNull(await service.GetFileForPatientAsync(file.Id, PatientUserId));
        Assert.Null(await service.GetFileForPatientAsync(file.Id, OtherPatientUserId));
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
            Id = OtherPatientUserId, UserName = "p2@x.com", Email = "p2@x.com", FullName = "Pat Two"
        });
        context.Users.Add(new ApplicationUser
        {
            Id = DoctorUserId, UserName = "d@x.com", Email = "d@x.com", FullName = "Dr. Doc"
        });
        context.Users.Add(new ApplicationUser
        {
            Id = OtherDoctorUserId, UserName = "d2@x.com", Email = "d2@x.com", FullName = "Dr. Other"
        });
        context.Patients.Add(new Patient { Id = 1, UserId = PatientUserId });
        context.Patients.Add(new Patient { Id = 2, UserId = OtherPatientUserId });
        context.Doctors.Add(new Doctor { Id = 1, UserId = DoctorUserId, IsApproved = true });
        context.Doctors.Add(new Doctor { Id = 2, UserId = OtherDoctorUserId, IsApproved = true });
        context.SaveChanges();
        return context;
    }

    private static Appointment SeedAppointment(ApplicationDbContext context, AppointmentStatus status)
    {
        var appointment = new Appointment
        {
            DoctorId = 1,
            PatientId = 1,
            StartAt = DateTime.UtcNow.AddDays(-1),
            EndAt = DateTime.UtcNow.AddDays(-1).AddMinutes(30),
            Status = status
        };
        context.Appointments.Add(appointment);
        context.SaveChanges();
        return appointment;
    }
}
