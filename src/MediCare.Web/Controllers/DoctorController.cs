using System.Security.Claims;

using MediCare.Data.Entities;
using MediCare.Services;
using MediCare.Services.Interfaces;
using MediCare.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

[Authorize(Roles = "Doctor")]
public class DoctorController : Controller
{
    private readonly IDoctorService _doctors;
    private readonly IAppointmentService _appointments;
    private readonly IScheduleService _schedules;

    public DoctorController(
        IDoctorService doctors,
        IAppointmentService appointments,
        IScheduleService schedules)
    {
        _doctors = doctors;
        _appointments = appointments;
        _schedules = schedules;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard(DateTime? date)
    {
        var doctor = await CurrentDoctorAsync();
        if (doctor is null || !doctor.IsApproved || !doctor.IsActive)
        {
            return View("PendingApproval");
        }

        var day = (date ?? CairoTime.ToCairo(DateTime.UtcNow)).Date;
        var all = await _appointments.ListForDoctorAsync(doctor.Id);
        var weekStart = day.AddDays(-(int)day.DayOfWeek);

        var model = new DoctorDashboardViewModel
        {
            Date = day,
            Appointments = all
                .Where(a => a.StartAt >= day && a.StartAt < day.AddDays(1))
                .OrderBy(a => a.StartAt)
                .ToList(),
            WeekAppointments = all
                .Where(a => a.StartAt >= weekStart && a.StartAt < weekStart.AddDays(7))
                .OrderBy(a => a.StartAt)
                .ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Schedule()
    {
        var doctor = await CurrentDoctorAsync();
        if (doctor is null || !doctor.IsApproved || !doctor.IsActive)
        {
            return View("PendingApproval");
        }

        var model = new DoctorScheduleViewModel
        {
            Schedules = await _schedules.ListSchedulesAsync(UserId),
            Vacations = await _schedules.ListVacationsAsync(UserId)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddSchedule(DayOfWeek day, TimeOnly startTime, TimeOnly endTime, int slotDurationMinutes)
    {
        try
        {
            await _schedules.AddScheduleAsync(UserId, day, startTime, endTime, slotDurationMinutes);
            TempData["Message"] = "Working hours saved.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Schedule");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSchedule(int id)
    {
        try
        {
            await _schedules.DeleteScheduleAsync(UserId, id);
            TempData["Message"] = "Working hours removed.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Schedule");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddVacation(DateOnly startDate, DateOnly endDate, string? reason)
    {
        try
        {
            await _schedules.AddVacationAsync(UserId, startDate, endDate, reason);
            TempData["Message"] = "Vacation saved.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Schedule");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVacation(int id)
    {
        try
        {
            await _schedules.DeleteVacationAsync(UserId, id);
            TempData["Message"] = "Vacation removed.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Schedule");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        try
        {
            await _appointments.ConfirmAsync(id, UserId);
            TempData["Message"] = "Appointment confirmed.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Dashboard");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? reason)
    {
        try
        {
            await _appointments.RejectAsync(id, UserId, reason);
            TempData["Message"] = "Appointment rejected.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Dashboard");
    }

    private Task<Doctor?> CurrentDoctorAsync()
    {
        return _doctors.GetByUserIdAsync(UserId);
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
