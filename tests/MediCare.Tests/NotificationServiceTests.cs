using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Services.Implementations;
using MediCare.Services.Interfaces;
using MediCare.Services.Notifications;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace MediCare.Tests;

/// <summary>
/// Notification tests (SCRUM-23): preferences are honored, receipts are
/// recorded, and the 24 hour reminder is sent once only. The SMS/email
/// senders run with empty credentials here, so they report failure instead
/// of calling real Twilio/SendGrid.
/// </summary>
public class NotificationServiceTests
{
    private sealed class FakePublisher : INotificationPublisher
    {
        public List<(string UserId, string Message)> Sent { get; } = new();

        public Task SendToUserAsync(string userId, string message)
        {
            Sent.Add((userId, message));
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task NotifyAsync_with_preference_none_sends_only_in_app()
    {
        var provider = CreateProvider(NotificationPreference.None);
        var service = provider.GetRequiredService<INotificationService>();
        var context = provider.GetRequiredService<ApplicationDbContext>();
        var appointment = SeedAppointment(context);

        await service.NotifyAsync(appointment.Id, NotificationType.Confirmation, "patient-user", "Confirmed");

        var receipts = await context.NotificationReceipts.ToListAsync();
        Assert.Single(receipts);
        Assert.Equal(NotificationChannel.InApp, receipts[0].Channel);
        Assert.True(receipts[0].Success);
    }

    [Fact]
    public async Task NotifyAsync_with_preference_both_attempts_sms_and_email()
    {
        var provider = CreateProvider(NotificationPreference.Both, email: "p@x.com", phone: null);
        var service = provider.GetRequiredService<INotificationService>();
        var context = provider.GetRequiredService<ApplicationDbContext>();
        var appointment = SeedAppointment(context);

        await service.NotifyAsync(appointment.Id, NotificationType.Booking, "doctor-user", "New booking");

        var receipts = await context.NotificationReceipts.ToListAsync();
        Assert.Equal(3, receipts.Count);
        Assert.Contains(receipts, r => r.Channel == NotificationChannel.InApp && r.Success);
        Assert.Contains(receipts, r => r.Channel == NotificationChannel.Sms && !r.Success);
        Assert.Contains(receipts, r => r.Channel == NotificationChannel.Email && !r.Success);
    }

    [Fact]
    public async Task Reminder_is_sent_once_only()
    {
        var provider = CreateProvider(NotificationPreference.None);
        var context = provider.GetRequiredService<ApplicationDbContext>();
        var appointment = SeedAppointment(context, startInHours: 24);
        var reminder = new AppointmentReminderService(
            provider.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<AppointmentReminderService>.Instance);

        await reminder.SendDueRemindersAsync();
        await reminder.SendDueRemindersAsync();

        var receipts = await context.NotificationReceipts
            .Where(r => r.Type == NotificationType.Reminder)
            .ToListAsync();
        Assert.Single(receipts);
        Assert.True(receipts[0].Success);
    }

    private static ServiceProvider CreateProvider(
        NotificationPreference preference, string? email = null, string? phone = null)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
        services.AddScoped<MediCare.Data.Interfaces.IUnitOfWork, UnitOfWork>();
        services.Configure<NotificationOptions>(_ => { });
        services.AddScoped<SmsSender>();
        services.AddScoped<EmailSender>();
        services.AddScoped<NotificationFactory>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddSingleton<INotificationPublisher>(new FakePublisher());

        var provider = services.BuildServiceProvider();
        var context = provider.GetRequiredService<ApplicationDbContext>();

        context.Users.Add(new ApplicationUser
        {
            Id = "patient-user", UserName = "p@x.com", Email = "p@x.com",
            FullName = "Pat", NotificationPreference = preference,
            PhoneNumber = phone
        });
        context.Users.Add(new ApplicationUser
        {
            Id = "doctor-user", UserName = "d@x.com", Email = email ?? "d@x.com",
            FullName = "Dr. Doc", NotificationPreference = preference,
            PhoneNumber = phone
        });
        context.Patients.Add(new Patient { Id = 1, UserId = "patient-user" });
        context.Doctors.Add(new Doctor { Id = 1, UserId = "doctor-user", IsApproved = true });
        context.SaveChanges();
        return provider;
    }

    private static Appointment SeedAppointment(ApplicationDbContext context, int startInHours = 48)
    {
        var appointment = new Appointment
        {
            DoctorId = 1,
            PatientId = 1,
            StartAt = DateTime.UtcNow.AddHours(startInHours),
            EndAt = DateTime.UtcNow.AddHours(startInHours).AddMinutes(30),
            Status = AppointmentStatus.Confirmed
        };
        context.Appointments.Add(appointment);
        context.SaveChanges();
        return appointment;
    }
}
