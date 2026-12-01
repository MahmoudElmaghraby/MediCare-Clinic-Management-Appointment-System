using System.Security.Claims;

using MediCare.Services.Implementations;
using MediCare.Services.Interfaces;
using MediCare.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

[Authorize]
public class MedicalRecordsController : Controller
{
    private readonly IMedicalRecordService _records;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public MedicalRecordsController(
        IMedicalRecordService records,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _records = records;
        _configuration = configuration;
        _environment = environment;
    }

    [Authorize(Roles = "Doctor")]
    [HttpGet]
    public async Task<IActionResult> Create(int appointmentId)
    {
        var existing = await _records.GetByAppointmentIdAsync(appointmentId);
        if (existing is not null)
        {
            return RedirectToAction("Details", new { appointmentId });
        }

        return View(new MedicalRecordViewModel { AppointmentId = appointmentId });
    }

    [Authorize(Roles = "Doctor")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MedicalRecordViewModel model, List<IFormFile>? files)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            // Validate every file before anything is saved, so a bad file
            // rejects the whole request and nothing is stored.
            if (files is not null)
            {
                foreach (var file in files)
                {
                    MedicalRecordService.ValidateFile(file.FileName, file.ContentType, file.Length);
                }
            }

            var record = await _records.CreateAsync(
                UserId, model.AppointmentId, model.Diagnosis,
                model.Symptoms, model.Treatment, model.Notes);

            if (files is not null)
            {
                foreach (var file in files)
                {
                    var storedPath = await SaveFileAsync(file);
                    await _records.AddFileAsync(
                        UserId, record.Id, file.FileName, file.ContentType, file.Length, storedPath);
                }
            }

            return RedirectToAction("Details", new { appointmentId = model.AppointmentId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int appointmentId)
    {
        var record = await _records.GetByAppointmentIdAsync(appointmentId);
        if (record is null)
        {
            return NotFound();
        }

        if (User.IsInRole("Patient"))
        {
            var own = await _records.GetForPatientAsync(record.Id, UserId);
            if (own is null)
            {
                return Forbid();
            }
        }
        else if (User.IsInRole("Doctor"))
        {
            var own = await _records.GetForDoctorAsync(record.Id, UserId);
            if (own is null)
            {
                return Forbid();
            }
        }
        else
        {
            return Forbid();
        }

        return View(record);
    }

    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        var file = User.IsInRole("Doctor")
            ? await _records.GetFileForDoctorAsync(id, UserId)
            : await _records.GetFileForPatientAsync(id, UserId);

        if (file is null || !System.IO.File.Exists(file.StoredPath))
        {
            return NotFound();
        }

        return PhysicalFile(file.StoredPath, file.ContentType, file.OriginalFileName);
    }

    private async Task<string> SaveFileAsync(IFormFile file)
    {
        var root = _configuration["FileStorage:RootPath"];
        if (string.IsNullOrWhiteSpace(root))
        {
            root = Path.Combine(_environment.ContentRootPath, "App_Data", "uploads");
        }

        Directory.CreateDirectory(root);
        var storedName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
        var storedPath = Path.Combine(root, storedName);

        await using var stream = System.IO.File.Create(storedPath);
        await file.CopyToAsync(stream);

        return storedPath;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
