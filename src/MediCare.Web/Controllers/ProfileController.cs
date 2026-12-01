using System.Security.Claims;

using MediCare.Services.Interfaces;
using MediCare.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

[Authorize(Roles = "Patient")]
public class ProfileController : Controller
{
    private readonly IProfileService _profile;

    public ProfileController(IProfileService profile)
    {
        _profile = profile;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var data = await _profile.GetProfileAsync(UserId);
        if (data is null)
        {
            return NotFound();
        }

        return View(data);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var data = await _profile.GetProfileAsync(UserId);
            return View("Index", data);
        }

        try
        {
            await _profile.UpdateProfileAsync(UserId, model.ToProfile());
            TempData["Message"] = "Profile updated.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction("Index");
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
}
