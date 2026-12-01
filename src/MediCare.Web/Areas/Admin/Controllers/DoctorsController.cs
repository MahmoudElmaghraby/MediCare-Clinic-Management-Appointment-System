using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Areas.Admin.Controllers;

/// <summary>
/// Admin approval of doctor accounts. Only admins can reach this area.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DoctorsController : Controller
{
    private readonly IAdminService _adminService;

    public DoctorsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public async Task<IActionResult> Index()
    {
        var doctors = await _adminService.ListDoctorsAsync();
        return View(doctors);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        await _adminService.ApproveDoctorAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        await _adminService.RejectDoctorAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
