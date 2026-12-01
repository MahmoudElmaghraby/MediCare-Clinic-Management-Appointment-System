using MediCare.Services;
using MediCare.Services.Interfaces;
using MediCare.Services.Notifications;
using MediCare.Web.Hubs;
using MediCare.Web.Services;
using QuestPDF.Infrastructure;

// PDF reports use the free community license.
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Registers ApplicationDbContext, the unit of work, and application services.
// The web project talks to MediCare.Services only. It does not reference MediCare.Data.
builder.Services.AddMediCareServices(builder.Configuration);
builder.Services.AddScoped<INotificationPublisher, SignalRNotificationPublisher>();
builder.Services.AddSignalR();
builder.Services.AddHostedService<AppointmentReminderService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.MigrateMediCareAsync();
    await scope.ServiceProvider.SeedMediCareAsync(builder.Configuration, app.Environment.IsDevelopment());
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapHub<NotificationHub>("/hubs/notifications");

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Doctors}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

// Makes the entry point visible to the integration tests.
public partial class Program { }
