using MediCare.Services.Interfaces;
using MediCare.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediCare.Web.Controllers;

public class DoctorsController : Controller
{
    private readonly IDoctorService _doctorService;
    private readonly ISpecializationService _specializationService;
    private readonly IAppointmentService _appointmentService;

    public DoctorsController(
        IDoctorService doctorService,
        ISpecializationService specializationService,
        IAppointmentService appointmentService)
    {
        _doctorService = doctorService;
        _specializationService = specializationService;
        _appointmentService = appointmentService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DoctorFilterViewModel filter)
    {
        filter.Specializations = await _specializationService.ListAsync();
        filter.Doctors = await _doctorService.ListApprovedAsync(
            filter.SpecializationId,
            filter.Location,
            filter.AvailabilityDay);

        return View(filter);
    }

    [HttpGet("Doctors/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var doctor = await _doctorService.GetApprovedByIdAsync(id);
        if (doctor is null)
        {
            return NotFound();
        }

        return View(doctor);
    }

    [HttpGet("/api/doctors/{id}/slots")]
    [Authorize]
    public async Task<IActionResult> Slots(int id, DateTime from, DateTime to)
    {
        var slots = await _appointmentService.GetAvailableSlotsAsync(
            id, from.ToUniversalTime(), to.ToUniversalTime());

        return Json(slots.Select(slot => new
        {
            title = "Available",
            start = slot.StartAt.ToString("o"),
            end = slot.EndAt.ToString("o")
        }));
    }
}
