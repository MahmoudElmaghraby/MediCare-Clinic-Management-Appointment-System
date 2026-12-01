using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;

namespace MediCare.Services.Implementations;

/// <summary>
/// Count-based reporting. Aggregations run in memory over the clinic's
/// appointments, which is fine at this scale; the numbers always come
/// straight from the database.
/// </summary>
public class ReportService : IReportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<ChartPoint>> AppointmentsPerDoctorAsync()
    {
        var appointments = await _unitOfWork.Appointments.ListAllAsync();
        return appointments
            .GroupBy(a => a.Doctor?.User?.FullName ?? "Unknown")
            .Select(g => new ChartPoint(g.Key, g.Count()))
            .OrderByDescending(p => p.Count)
            .ToList();
    }

    public async Task<List<ChartPoint>> AppointmentsBySpecializationAsync()
    {
        var appointments = await _unitOfWork.Appointments.ListAllAsync();
        return appointments
            .GroupBy(a => a.Doctor?.Specialization?.Name ?? "General")
            .Select(g => new ChartPoint(g.Key, g.Count()))
            .OrderByDescending(p => p.Count)
            .ToList();
    }

    public async Task<List<MonthlyPoint>> MonthlyTrendAsync()
    {
        var appointments = await _unitOfWork.Appointments.ListAllAsync();
        return appointments
            .GroupBy(a => a.StartAt.ToString("yyyy-MM"))
            .Select(g => new MonthlyPoint(g.Key, g.Count()))
            .OrderBy(p => p.Month)
            .ToList();
    }

    public async Task<int> CancellationCountAsync()
    {
        var appointments = await _unitOfWork.Appointments.ListAsync();
        return appointments.Count(a => a.Status == AppointmentStatus.Cancelled);
    }

    public async Task<List<MonthlyPoint>> NewPatientsPerMonthAsync()
    {
        var patients = await _unitOfWork.Patients.ListAllAsync();
        return patients
            .GroupBy(p => p.User?.CreatedAt.ToString("yyyy-MM") ?? "Unknown")
            .Select(g => new MonthlyPoint(g.Key, g.Count()))
            .OrderBy(p => p.Month)
            .ToList();
    }
}
