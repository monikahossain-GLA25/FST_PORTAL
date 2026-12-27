
using FST_PORTAL.Models;
using FST_PORTAL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace PortalReports.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class HomeController : Controller
{
    private readonly ReportStore _store;
    private readonly ILogger<HomeController> _logger;

    public HomeController(
        ReportStore store,
        ILogger<HomeController> logger)
    {
        _store = store;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> DemoCopy(
        long? companyId,
        CancellationToken token)
    {
        var report = new Report
        {
            CompanyId = companyId
        };

        if (!ModelState.IsValid)
        {
            report.Message = "Please select a valid company.";
        }

        try
        {
            await _store.Load(report, token);
        }
        catch (Exception ex) when (
            ex is SqlException or
            InvalidDataException or
            IOException or
            InvalidOperationException or
            InvalidCastException or
            IndexOutOfRangeException or
            ArgumentException or
            FormatException or
            OverflowException)
        {
            _logger.LogError(
                ex,
                "Error loading financial statements"
            );

            report.Message = ex is InvalidDataException
                ? ex.Message
                : "Unable to load financial statements. Check server logs.";
        }

        return View(report);
    }
}
