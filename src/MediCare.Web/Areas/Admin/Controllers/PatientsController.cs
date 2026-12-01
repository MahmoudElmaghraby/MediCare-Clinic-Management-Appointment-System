using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Areas.Admin.Controllers;

/// <summary>
/// Admin view of patients: search by name or email, deactivate or
/// reactivate accounts.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class PatientsController : Controller
{
    private readonly IAdminService _adminService;

    public PatientsController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public async Task<IActionResult> Index(string? search)
    {
        ViewBag.Search = search;
        var patients = await _adminService.ListPatientsAsync(search);
        return View(patients);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(int id, bool isActive, string? search)
    {
        await _adminService.SetPatientActiveAsync(id, isActive);
        return RedirectToAction(nameof(Index), new { search });
    }
}
