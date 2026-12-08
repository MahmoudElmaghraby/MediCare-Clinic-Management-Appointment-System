using MediCare.Data;
using MediCare.Services.Factories;
using MediCare.Services.Implementations;
using MediCare.Services.Interfaces;
using MediCare.Services.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediCare.Services;

/// <summary>
/// Composition helper used by Program.cs.
/// The web project calls this method and does not reference MediCare.Data.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddMediCareServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMediCareData(configuration);

        services.Configure<NotificationOptions>(options =>
        {
            options.TwilioAccountSid = configuration["Twilio:AccountSid"];
            options.TwilioAuthToken = configuration["Twilio:AuthToken"];
            options.TwilioFromNumber = configuration["Twilio:FromNumber"];
            options.SendGridApiKey = configuration["SendGrid:ApiKey"];
            options.SendGridFromEmail = configuration["SendGrid:FromEmail"];
            options.SendGridFromName = configuration["SendGrid:FromName"];
            options.SmtpHost = configuration["Smtp:Host"];
            options.SmtpPort = int.TryParse(configuration["Smtp:Port"], out var smtpPort) ? smtpPort : 587;
            options.SmtpUsername = configuration["Smtp:Username"];
            options.SmtpPassword = configuration["Smtp:Password"];
            options.SmtpFromEmail = configuration["Smtp:FromEmail"];
            options.SmtpFromName = configuration["Smtp:FromName"];
            options.TextbeeApiKey = configuration["Textbee:ApiKey"];
            options.TextbeeBaseUrl = configuration["Textbee:BaseUrl"];
        });

        services.AddHttpClient();

        services.AddSingleton<SpecializationFactory>();
        services.AddSingleton<AppointmentFactory>();
        services.AddScoped<ISpecializationService, SpecializationService>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<IMedicalRecordService, MedicalRecordService>();
        services.AddScoped<IPrescriptionService, PrescriptionService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<SmsSender>();
        services.AddScoped<TextbeeSmsSender>();
        services.AddScoped<EmailSender>();
        services.AddScoped<SmtpEmailSender>();
        services.AddScoped<NotificationFactory>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAccountService, AccountService>();

        return services;
    }

    /// <summary>
    /// Applies pending EF Core migrations. Only for relational databases
    /// (SQL Server / Azure SQL); InMemory and other non-relational
    /// providers used in tests skip this. Call it at startup before
    /// seeding, so a fresh hosted database works without a manual
    /// `dotnet ef database update`.
    /// </summary>
    public static async Task MigrateMediCareAsync(this IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        if (!context.Database.IsRelational())
        {
            return;
        }

        if (string.Equals(context.Database.ProviderName, "Microsoft.EntityFrameworkCore.Sqlite", StringComparison.Ordinal))
        {
            // SQLite has no migration set (the migrations are SQL Server);
            // create the schema from the current model instead. The file
            // folder must exist first, otherwise SQLite fails to open it.
            var file = context.Database.GetDbConnection().DataSource;
            var directory = Path.GetDirectoryName(Path.GetFullPath(file));
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await context.Database.EnsureCreatedAsync();
            return;
        }

        await context.Database.MigrateAsync();
    }

    public static async Task SeedMediCareAsync(
        this IServiceProvider services,
        IConfiguration configuration,
        bool isDevelopment)
    {
        await RoleSeeder.SeedRolesAsync(services);
        await AdminSeeder.SeedAdminAsync(services, configuration, isDevelopment);
        await DataSeeder.SeedCatalogAsync(services);
        await DemoSeeder.SeedDemoDataAsync(services, isDevelopment, configuration["Seed:DemoData"] == "true");
    }
}
