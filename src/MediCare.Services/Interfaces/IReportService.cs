namespace MediCare.Services.Interfaces;

/// <summary>
/// One point on a chart: a label and a count.
/// </summary>
public record ChartPoint(string Label, int Count);

/// <summary>
/// One month on a trend chart, formatted yyyy-MM.
/// </summary>
public record MonthlyPoint(string Month, int Count);

/// <summary>
/// Count-based reporting for the admin dashboard. No revenue, no payments.
/// </summary>
public interface IReportService
{
    Task<List<ChartPoint>> AppointmentsPerDoctorAsync();

    Task<List<ChartPoint>> AppointmentsBySpecializationAsync();

    Task<List<MonthlyPoint>> MonthlyTrendAsync();

    Task<int> CancellationCountAsync();

    Task<List<MonthlyPoint>> NewPatientsPerMonthAsync();
}
