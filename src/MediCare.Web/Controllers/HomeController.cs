using System.Diagnostics;
using MediCare.Services.Interfaces;
using MediCare.Web.Models;
using MediCare.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IDoctorService _doctorService;
    private readonly ISpecializationService _specializationService;

    public HomeController(
        ILogger<HomeController> logger,
        IDoctorService doctorService,
        ISpecializationService specializationService)
    {
        _logger = logger;
        _doctorService = doctorService;
        _specializationService = specializationService;
    }

    public async Task<IActionResult> Index()
    {
        var doctors = await _doctorService.ListApprovedAsync();
        var specializations = await _specializationService.ListAsync();

        var model = new HomeViewModel
        {
            FeaturedDoctors = doctors.Take(6).ToList(),
            Specializations = specializations,
            DoctorCount = doctors.Count,
            SpecializationCount = specializations.Count
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [Authorize(Roles = "Doctor")]
    public IActionResult DoctorArea()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
