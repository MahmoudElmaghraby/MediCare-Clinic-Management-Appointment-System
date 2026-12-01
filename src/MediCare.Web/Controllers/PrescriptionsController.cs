using System.Security.Claims;

using MediCare.Services.Interfaces;
using MediCare.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

[Authorize]
public class PrescriptionsController : Controller
{
    private readonly IPrescriptionService _prescriptions;

    public PrescriptionsController(IPrescriptionService prescriptions)
    {
        _prescriptions = prescriptions;
    }

    [Authorize(Roles = "Doctor")]
    [HttpGet]
    public async Task<IActionResult> Create(int appointmentId)
    {
        var existing = await _prescriptions.GetByAppointmentIdAsync(appointmentId);
        if (existing is not null)
        {
            return RedirectToAction("Details", new { id = existing.Id });
        }

        return View(new PrescriptionViewModel { AppointmentId = appointmentId });
    }

    [Authorize(Roles = "Doctor")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PrescriptionViewModel model)
    {
        var items = model.Items
            .Where(item => !string.IsNullOrWhiteSpace(item.MedicationName))
            .ToList();

        if (items.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "A prescription needs at least one medication.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var prescription = await _prescriptions.CreateAsync(
                UserId, model.AppointmentId, model.Notes, items);
            return RedirectToAction("Details", new { id = prescription.Id });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var prescription = await _prescriptions.GetByIdAsync(id);
        if (prescription is null)
        {
            return NotFound();
        }

        if (User.IsInRole("Patient") && prescription.Patient?.UserId != UserId)
        {
            return Forbid();
        }

        if (User.IsInRole("Doctor") && prescription.Doctor?.UserId != UserId)
        {
            return Forbid();
        }

        if (!User.IsInRole("Patient") && !User.IsInRole("Doctor"))
        {
            return Forbid();
        }

        return View(prescription);
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
