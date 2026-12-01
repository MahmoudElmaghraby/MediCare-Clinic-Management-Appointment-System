using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Areas.Admin.Controllers;

/// <summary>
/// Admin CRUD for specializations. A specialization that doctors use
/// cannot be deleted.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SpecializationsController : Controller
{
    private readonly ISpecializationService _specializationService;

    public SpecializationsController(ISpecializationService specializationService)
    {
        _specializationService = specializationService;
    }

    public async Task<IActionResult> Index()
    {
        var specializations = await _specializationService.ListAsync();
        return View(specializations);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string? description)
    {
        try
        {
            await _specializationService.CreateAsync(name, description);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var specialization = await _specializationService.GetByIdAsync(id);
        if (specialization is null)
        {
            return NotFound();
        }

        return View(specialization);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string name, string? description)
    {
        try
        {
            await _specializationService.UpdateAsync(id, name, description);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var specialization = await _specializationService.GetByIdAsync(id);
            return View(specialization);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _specializationService.DeleteAsync(id);
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
