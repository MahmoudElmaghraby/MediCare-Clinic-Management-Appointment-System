using System.Net;
using System.Text.RegularExpressions;

using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MediCare.Tests;

/// <summary>
/// End-to-end tests for records, prescriptions, and authorization
/// (SCRUM-25). The app runs with an InMemory database and mocked senders:
/// no real Twilio/SendGrid call is made. These tests need a working
/// `dotnet test` host; they compile here and run in CI / on a dev machine.
/// </summary>
public class MedicalRecordIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public MedicalRecordIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    /// <summary>
    /// A client backed by its own InMemory database, so tests cannot see
    /// each other's seeded data.
    /// </summary>
    private (HttpClient Client, WebApplicationFactory<Program> Factory) CreateClient()
    {
        var dbName = "IntegrationTests-" + Guid.NewGuid();
        var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var toRemove = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)
                        || d.ServiceType == typeof(ApplicationDbContext))
                    .ToList();
                foreach (var descriptor in toRemove)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseInMemoryDatabase(dbName));
            });
        });
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
        return (client, factory);
    }

    [Fact]
    public async Task Doctor_creates_record_and_patient_views_it_but_other_patient_cannot()
    {
        var (client, factory) = CreateClient();

        await SeedAsync(factory);
        await LoginAsync(client, "doctor@example.com", "Doctor123!");

        var recordForm = await GetFormAsync(client, "/MedicalRecords/Create?appointmentId=1");
        var createResponse = await client.PostAsync("/MedicalRecords/Create", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["AppointmentId"] = "1",
                ["Diagnosis"] = "Flu",
                ["Symptoms"] = "Fever",
                ["Treatment"] = "Rest",
                ["Notes"] = "",
                ["__RequestVerificationToken"] = recordForm
            }));
        Assert.Equal(HttpStatusCode.Redirect, createResponse.StatusCode);

        await LoginAsync(client, "patient@example.com", "Patient123!");
        var details = await client.GetAsync("/MedicalRecords/Details?appointmentId=1");
        Assert.Equal(HttpStatusCode.OK, details.StatusCode);
        Assert.Contains("Flu", await details.Content.ReadAsStringAsync());

        await LoginAsync(client, "other@example.com", "Other123!");
        var forbidden = await client.GetAsync("/MedicalRecords/Details?appointmentId=1");
        Assert.True(
            forbidden.StatusCode == HttpStatusCode.Forbidden
            || forbidden.StatusCode == HttpStatusCode.Redirect);
    }

    [Fact]
    public async Task Upload_of_disallowed_file_type_is_rejected()
    {
        var (client, factory) = CreateClient();

        await SeedAsync(factory);
        await LoginAsync(client, "doctor@example.com", "Doctor123!");

        var token = await GetFormAsync(client, "/MedicalRecords/Create?appointmentId=1");
        using var content = new MultipartFormDataContent();
        content.Add(new StringContent("1"), "AppointmentId");
        content.Add(new StringContent("Flu"), "Diagnosis");
        content.Add(new StringContent(token), "__RequestVerificationToken");
        content.Add(new ByteArrayContent(new byte[] { 0x4D, 0x5A }), "files", "virus.exe");

        var response = await client.PostAsync("/MedicalRecords/Create", content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Only PDF", await response.Content.ReadAsStringAsync());

        using var scope = factory.Services.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        Assert.Empty(await unitOfWork.MedicalFiles.ListAsync());
    }

    private async Task SeedAsync(WebApplicationFactory<Program> factory)
    {
        using var scope = factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();

        foreach (var role in new[] { "Patient", "Doctor", "Admin" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var doctor = await CreateUserAsync(userManager, "doctor@example.com", "Dr. Doc", "Doctor123!", "Doctor");
        var patient = await CreateUserAsync(userManager, "patient@example.com", "Pat", "Patient123!", "Patient");
        await CreateUserAsync(userManager, "other@example.com", "Other Pat", "Other123!", "Patient");

        await unitOfWork.Doctors.AddAsync(new Doctor
        {
            UserId = doctor.Id, IsApproved = true, IsActive = true
        });
        await unitOfWork.Patients.AddAsync(new Patient { UserId = patient.Id });
        var patients = await unitOfWork.Patients.ListAsync();
        var doctors = await unitOfWork.Doctors.ListAsync();
        await unitOfWork.Appointments.AddAsync(new Appointment
        {
            DoctorId = doctors[0].Id,
            PatientId = patients[0].Id,
            StartAt = DateTime.UtcNow.AddDays(-1),
            EndAt = DateTime.UtcNow.AddDays(-1).AddMinutes(30),
            Status = AppointmentStatus.Confirmed
        });
        await unitOfWork.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string fullName,
        string password,
        string role)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            return existing;
        }

        var user = new ApplicationUser { UserName = email, Email = email, FullName = fullName };
        var result = await userManager.CreateAsync(user, password);
        Assert.True(result.Succeeded);
        await userManager.AddToRoleAsync(user, role);
        return user;
    }

    private static async Task LoginAsync(HttpClient client, string email, string password)
    {
        var token = await GetFormAsync(client, "/Account/Login");
        var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Email"] = email,
                ["Password"] = password,
                ["RememberMe"] = "false",
                ["__RequestVerificationToken"] = token
            }));
        Assert.True(
            response.StatusCode == HttpStatusCode.Redirect
            || response.StatusCode == HttpStatusCode.OK);
    }

    private static async Task<string> GetFormAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();
        var match = Regex.Match(html,
            "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(match.Success, "Anti-forgery token not found on " + url);
        return match.Groups[1].Value;
    }
}
