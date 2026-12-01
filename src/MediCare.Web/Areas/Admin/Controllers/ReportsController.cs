using ClosedXML.Excel;
using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MediCare.Web.Areas.Admin.Controllers;

/// <summary>
/// Admin reports: charts as JSON for Chart.js, plus PDF and Excel exports.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ReportsController : Controller
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Cancellations = await _reportService.CancellationCountAsync();
        return View();
    }

    public async Task<IActionResult> PerDoctor()
    {
        return Json(await _reportService.AppointmentsPerDoctorAsync());
    }

    public async Task<IActionResult> BySpecialization()
    {
        return Json(await _reportService.AppointmentsBySpecializationAsync());
    }

    public async Task<IActionResult> MonthlyTrend()
    {
        return Json(await _reportService.MonthlyTrendAsync());
    }

    public async Task<IActionResult> NewPatientsPerMonth()
    {
        return Json(await _reportService.NewPatientsPerMonthAsync());
    }

    public async Task<IActionResult> ExportPdf()
    {
        var perDoctor = await _reportService.AppointmentsPerDoctorAsync();
        var trend = await _reportService.MonthlyTrendAsync();
        var cancellations = await _reportService.CancellationCountAsync();

        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.Header().Text("MediCare — Appointments report").FontSize(18).Bold();
                page.Content().Column(column =>
                {
                    column.Item().PaddingTop(10).Text($"Cancelled appointments: {cancellations}");

                    column.Item().PaddingTop(10).Text("Appointments per doctor").Bold();
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(3);
                            c.RelativeColumn(1);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Text("Doctor").Bold();
                            header.Cell().Text("Appointments").Bold();
                        });
                        foreach (var point in perDoctor)
                        {
                            table.Cell().Text(point.Label);
                            table.Cell().Text(point.Count.ToString());
                        }
                    });

                    column.Item().PaddingTop(10).Text("Monthly trend").Bold();
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(3);
                            c.RelativeColumn(1);
                        });
                        table.Header(header =>
                        {
                            header.Cell().Text("Month").Bold();
                            header.Cell().Text("Appointments").Bold();
                        });
                        foreach (var point in trend)
                        {
                            table.Cell().Text(point.Month);
                            table.Cell().Text(point.Count.ToString());
                        }
                    });
                });
                page.Footer().AlignCenter().Text("MediCare Clinic");
            });
        }).GeneratePdf();

        return File(bytes, "application/pdf", "medicare-report.pdf");
    }

    public async Task<IActionResult> ExportExcel()
    {
        var perDoctor = await _reportService.AppointmentsPerDoctorAsync();
        var trend = await _reportService.MonthlyTrendAsync();

        using var workbook = new XLWorkbook();

        var doctorsSheet = workbook.Worksheets.Add("Per doctor");
        doctorsSheet.Cell(1, 1).Value = "Doctor";
        doctorsSheet.Cell(1, 2).Value = "Appointments";
        var row = 2;
        foreach (var point in perDoctor)
        {
            doctorsSheet.Cell(row, 1).Value = point.Label;
            doctorsSheet.Cell(row, 2).Value = point.Count;
            row++;
        }
        doctorsSheet.Columns().AdjustToContents();

        var trendSheet = workbook.Worksheets.Add("Monthly trend");
        trendSheet.Cell(1, 1).Value = "Month";
        trendSheet.Cell(1, 2).Value = "Appointments";
        row = 2;
        foreach (var point in trend)
        {
            trendSheet.Cell(row, 1).Value = point.Month;
            trendSheet.Cell(row, 2).Value = point.Count;
            row++;
        }
        trendSheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return File(stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "medicare-report.xlsx");
    }
}
