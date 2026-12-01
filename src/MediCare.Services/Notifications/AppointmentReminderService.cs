using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MediCare.Services.Notifications;

/// <summary>
/// Sends a reminder 24 hours before a Confirmed appointment, once only.
/// Runs hourly; the NotificationReceipt table is the guard against repeats.
/// </summary>
public class AppointmentReminderService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AppointmentReminderService> _logger;

    public AppointmentReminderService(
        IServiceScopeFactory scopeFactory,
        ILogger<AppointmentReminderService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await SendDueRemindersAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send appointment reminders.");
            }
        }
    }

    public async Task SendDueRemindersAsync()
    {
        using var scope = _scopeFactory.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();

        var now = DateTime.UtcNow;
        var windowStart = now.AddHours(23);
        var windowEnd = now.AddHours(25);

        var due = (await unitOfWork.Appointments.ListAsync())
            .Where(a => a.Status == AppointmentStatus.Confirmed
                && a.StartAt > windowStart
                && a.StartAt <= windowEnd)
            .ToList();

        foreach (var appointment in due)
        {
            var alreadySent = (await unitOfWork.NotificationReceipts.FindAsync(r =>
                    r.AppointmentId == appointment.Id
                    && r.Type == NotificationType.Reminder
                    && r.Success))
                .Count > 0;
            if (alreadySent)
            {
                continue;
            }

            var patient = await unitOfWork.Patients.GetByIdAsync(appointment.PatientId);
            if (patient is null)
            {
                continue;
            }

            await notifications.NotifyAsync(
                appointment.Id,
                NotificationType.Reminder,
                patient.UserId,
                $"Reminder: your appointment is tomorrow at {CairoTime.ToCairo(appointment.StartAt):yyyy-MM-dd HH:mm} (Cairo time).");
        }
    }
}
