using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Tests;

/// <summary>
/// Doctor listing tests. Only approved, active doctors are listed, and the
/// specialization, location, and availability-day filters combine.
/// </summary>
public class DoctorServiceTests
{
    [Fact]
    public async Task ListApproved_hides_unapproved_and_inactive_doctors()
    {
        await using var context = CreateContext();
        Seed(context, approved: true, active: true, name: "Dr. Approved");
        Seed(context, approved: false, active: true, name: "Dr. Pending");
        Seed(context, approved: true, active: false, name: "Dr. Inactive");
        var service = new DoctorService(new UnitOfWork(context));

        var listed = await service.ListApprovedAsync();

        Assert.Single(listed);
        Assert.Equal("Dr. Approved", listed[0].User!.FullName);
    }

    [Fact]
    public async Task ListApproved_filters_by_specialization()
    {
        await using var context = CreateContext();
        var cardiology = AddSpecialization(context, "Cardiology");
        var dermatology = AddSpecialization(context, "Dermatology");
        Seed(context, approved: true, name: "Dr. Heart", specializationId: cardiology.Id);
        Seed(context, approved: true, name: "Dr. Skin", specializationId: dermatology.Id);
        var service = new DoctorService(new UnitOfWork(context));

        var listed = await service.ListApprovedAsync(specializationId: cardiology.Id);

        Assert.Single(listed);
        Assert.Equal("Dr. Heart", listed[0].User!.FullName);
    }

    [Fact]
    public async Task ListApproved_filters_by_location_case_insensitively()
    {
        await using var context = CreateContext();
        Seed(context, approved: true, name: "Dr. Cairo", location: "Cairo, Nasr City");
        Seed(context, approved: true, name: "Dr. Giza", location: "Giza");
        var service = new DoctorService(new UnitOfWork(context));

        var listed = await service.ListApprovedAsync(location: "cairo");

        Assert.Single(listed);
        Assert.Equal("Dr. Cairo", listed[0].User!.FullName);
    }

    [Fact]
    public async Task ListApproved_filters_by_availability_day()
    {
        await using var context = CreateContext();
        var mondayDoctor = Seed(context, approved: true, name: "Dr. Monday");
        Seed(context, approved: true, name: "Dr. Tuesday");
        await context.DoctorSchedules.AddAsync(new DoctorSchedule
        {
            DoctorId = mondayDoctor.Id,
            DayOfWeek = DayOfWeek.Monday,
            StartTime = new TimeOnly(9, 0),
            EndTime = new TimeOnly(13, 0),
            SlotDurationMinutes = 30
        });
        await context.SaveChangesAsync();
        var service = new DoctorService(new UnitOfWork(context));

        var listed = await service.ListApprovedAsync(availabilityDay: DayOfWeek.Monday);

        Assert.Single(listed);
        Assert.Equal("Dr. Monday", listed[0].User!.FullName);
    }

    [Fact]
    public async Task GetApprovedById_returns_null_for_unapproved_doctor()
    {
        await using var context = CreateContext();
        var pending = Seed(context, approved: false, name: "Dr. Pending");
        var service = new DoctorService(new UnitOfWork(context));

        Assert.Null(await service.GetApprovedByIdAsync(pending.Id));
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

    private static Doctor Seed(
        ApplicationDbContext context,
        bool approved,
        string name,
        bool active = true,
        int? specializationId = null,
        string? location = null)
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
            Location = location,
            IsApproved = approved,
            IsActive = active
        };
        context.Doctors.Add(doctor);
        context.SaveChanges();
        return doctor;
    }
}
