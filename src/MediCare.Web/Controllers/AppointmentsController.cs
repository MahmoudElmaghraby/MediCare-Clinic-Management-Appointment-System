using System.Security.Claims;

using MediCare.Services;
using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

[Authorize(Roles = "Patient")]
public class AppointmentsController : Controller
{
    private readonly IAppointmentService _appointments;

    public AppointmentsController(IAppointmentService appointments)
    {
        _appointments = appointments;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var appointments = await _appointments.ListForPatientUserAsync(UserId);
        return View(appointments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(int doctorId, DateTime startAt, string? notes)
    {
        try
        {
            await _appointments.BookAsync(UserId, doctorId, startAt.ToUniversalTime(), notes);
            TempData["Message"] = "Appointment requested. The doctor will confirm it.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Details", "Doctors", new { id = doctorId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string? reason)
    {
        try
        {
            await _appointments.CancelAsync(id, UserId, reason);
            TempData["Message"] = "Appointment cancelled.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reschedule(int id, DateTime newStartAt)
    {
        try
        {
            await _appointments.RescheduleAsync(id, UserId, CairoTime.ToUtc(newStartAt));
            TempData["Message"] = "Appointment rescheduled.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index");
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
