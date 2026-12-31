using Microsoft.AspNetCore.Mvc;
using StudioManagement.DTOs;
using StudioManagement.Services;

namespace StudioManagement.Controllers;

// Tahsilat raporu ve aylık aidat takibi isteklerini ReportService'e yönlendirir.
[ApiController]
[Route("api/reports")]
public class ReportsController(ReportService service) : ControllerBase
{
    // Örnek: GET /api/reports/getCollectionReport?date=2026-12-21 (tarih verilmezse bugün)
    [HttpGet("getCollectionReport")]
    public ActionResult<CollectionReportDto> GetCollectionReport([FromQuery] DateOnly? date)
    {
        return Ok(service.GetCollectionReport(date));
    }

    // Örnek: GET /api/reports/getDuesStatus?period=2026-12 (dönem verilmezse bu ay)
    [HttpGet("getDuesStatus")]
    public ActionResult<IReadOnlyList<DueStatusDto>> GetDuesStatus([FromQuery] string? period)
    {
        return Ok(service.GetDuesStatus(period));
    }
}
