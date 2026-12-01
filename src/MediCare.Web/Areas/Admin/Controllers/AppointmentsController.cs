using MediCare.Data.Entities;
using MediCare.Services;
using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MediCare.Web.Areas.Admin.Controllers;

/// <summary>
/// Admin appointment list with doctor, status and date filters and paging.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AppointmentsController : Controller
{
    private readonly IAdminService _adminService;

    public AppointmentsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public async Task<IActionResult> Index(
        int? doctorId,
        AppointmentStatus? status,
        DateTime? from,
        DateTime? to,
        int page = 1)
    {
        var doctors = await _adminService.ListDoctorsAsync();
        ViewBag.Doctors = new SelectList(doctors, "Id", "User.FullName", doctorId);
        ViewBag.Statuses = new SelectList(Enum.GetNames<AppointmentStatus>(), status?.ToString());
        ViewBag.DoctorId = doctorId;
        ViewBag.Status = status;
        ViewBag.From = from;
        ViewBag.To = to;

        var filter = new AdminAppointmentFilter(
            doctorId,
            status,
            from.HasValue ? CairoTime.ToUtc(from.Value) : null,
            to.HasValue ? CairoTime.ToUtc(to.Value.AddDays(1)) : null,
            page);

        var result = await _adminService.ListAppointmentsAsync(filter);
        return View(result);
    }
}
