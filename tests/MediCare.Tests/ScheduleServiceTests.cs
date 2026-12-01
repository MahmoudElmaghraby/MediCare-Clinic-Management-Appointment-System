using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Services.Implementations;
using Microsoft.EntityFrameworkCore;

namespace MediCare.Tests;

/// <summary>
/// Schedule tests (SCRUM-16): hours and vacations, overlap validation,
/// and availability.
/// </summary>
public class ScheduleServiceTests
{
    private const string DoctorUserId = "doctor-user";

    [Fact]
    public async Task AddScheduleAsync_rejects_overlapping_hours()
    {
        var context = CreateContext();
        var service = new ScheduleService(new UnitOfWork(context));

        await service.AddScheduleAsync(DoctorUserId, DayOfWeek.Monday,
            new TimeOnly(9, 0), new TimeOnly(13, 0), 30);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AddScheduleAsync(DoctorUserId, DayOfWeek.Monday,
                new TimeOnly(12, 0), new TimeOnly(15, 0), 30));

        Assert.Contains("overlap", error.Message);
    }

    [Fact]
    public async Task AddScheduleAsync_rejects_end_before_start()
    {
        var context = CreateContext();
        var service = new ScheduleService(new UnitOfWork(context));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AddScheduleAsync(DoctorUserId, DayOfWeek.Monday,
                new TimeOnly(13, 0), new TimeOnly(9, 0), 30));
    }

    [Fact]
    public async Task AddVacationAsync_rejects_end_before_start_and_overlap()
    {
        var context = CreateContext();
        var service = new ScheduleService(new UnitOfWork(context));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AddVacationAsync(DoctorUserId,
                new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 5)));

        await service.AddVacationAsync(DoctorUserId,
            new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 12));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.AddVacationAsync(DoctorUserId,
                new DateOnly(2026, 12, 11), new DateOnly(2026, 12, 15)));

        Assert.Contains("overlap", error.Message);
    }

    [Fact]
    public async Task IsDoctorAvailable_respects_hours_and_vacation()
    {
        var context = CreateContext();
        var service = new ScheduleService(new UnitOfWork(context));
        await service.AddScheduleAsync(DoctorUserId, DayOfWeek.Monday,
            new TimeOnly(9, 0), new TimeOnly(13, 0), 30);

        var monday = NextMondayAt(10, 0);
        Assert.True(await service.IsDoctorAvailable(1, monday));
        Assert.False(await service.IsDoctorAvailable(1, NextMondayAt(8, 0)));

        await service.AddVacationAsync(DoctorUserId,
            DateOnly.FromDateTime(MediCare.Services.CairoTime.ToCairo(monday)),
            DateOnly.FromDateTime(MediCare.Services.CairoTime.ToCairo(monday)));
        Assert.False(await service.IsDoctorAvailable(1, monday));
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new ApplicationDbContext(options);

        context.Users.Add(new ApplicationUser
        {
            Id = DoctorUserId, UserName = "doctor@example.com",
            Email = "doctor@example.com", FullName = "Dr. Doc"
        });
        context.Doctors.Add(new Doctor { Id = 1, UserId = DoctorUserId, IsApproved = true, IsActive = true });
        context.SaveChanges();
        return context;
    }

    private static DateTime NextMondayAt(int hour, int minute)
    {
        var today = MediCare.Services.CairoTime.ToCairo(DateTime.UtcNow).Date;
        var days = ((int)DayOfWeek.Monday - (int)today.DayOfWeek + 7) % 7;
        if (days == 0)
        {
            days = 7;
        }

        var monday = DateOnly.FromDateTime(today.AddDays(days));
        return MediCare.Services.CairoTime.ToUtc(monday.ToDateTime(new TimeOnly(hour, minute)));
    }
}
