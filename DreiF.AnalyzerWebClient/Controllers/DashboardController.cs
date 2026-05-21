using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DreiF.AnalyzerWebClient.Models;
using DreiF.AnalyzerWebClient.Services.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;
using DreiF.ImpactAnalyzer.Api.Application.Enums;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.AnalyzerWebClient.Controllers;
public class DashboardController : Controller
{
    private readonly IAnalyzerApiService _service;

    public DashboardController(IAnalyzerApiService service)
    {
        _service = service;
    }
    [HttpGet]
    public async Task<IActionResult> Index(
        Guid assetId,
        AnalysisDirection direction,
        GraphViewStrategy strategy,
        CancellationToken ct)
    {
        var vielModel = new ImpactAnalyzerDashboardViewModel()
        {
            AssetId = assetId == Guid.Empty ? string.Empty : assetId.ToString(),
        };
        if (assetId == Guid.Empty)
        {
            return View(vielModel);
        }

        var result = await _service.GetImpactAnalysisAsync(
            assetId,
            direction,
            strategy,
            ct);
        if (!result.IsSuccess)
        {
            if (result is ValidationResult<ImpactAnalysisReportDto> validationResult)
            {
                ViewBag.ValidationErrors = validationResult.Errors.ToArray();
            }
            else
            {
                ViewBag.GlobalError = result.ErrorInfo;
            }
            return View(vielModel);
        }

        vielModel.ImpactReport = result.Value;
        vielModel.MermaidMarkup = result.Value.MermaidMarkup;
        return View(vielModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}