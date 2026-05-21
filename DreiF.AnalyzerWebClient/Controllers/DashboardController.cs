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
        var viewModel = new ImpactAnalyzerDashboardViewModel()
        {
            AssetId = assetId == Guid.Empty ? string.Empty : assetId.ToString(),
        };
        var criticalHubs =  _service.GetCriticalHubsAsync(topN: 10, ct);
        var loopsAudit =  _service.AuditArchitecturalLoopsAsync(ct);
        await Task.WhenAll(criticalHubs, loopsAudit);
        var criticalHubsResult = criticalHubs.Result;
        var loopsAuditResult = loopsAudit.Result;
        if (criticalHubsResult.IsSuccess)
        {
            viewModel.TopRisks = criticalHubsResult.Value;
        }

        if (loopsAuditResult.IsSuccess)
        {
            viewModel.LoopAuditReport = loopsAuditResult.Value;
        }
        if (assetId == Guid.Empty)
        {
            if (viewModel.HasCriticalAlerts)
            {
                viewModel.MermaidMarkup = viewModel.LoopAuditReport.DetectedCycles.FirstOrDefault().ToString();
            }
            else
            {
                viewModel.MermaidMarkup = "graph TD\n    Clean[\"Keine zirkulären Abhängigkeiten im System gefunden!\"]";
            }
            return View(viewModel);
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
            return View(viewModel);
        }

        viewModel.ImpactReport = result.Value;
        viewModel.MermaidMarkup = result.Value.MermaidMarkup;
        return View(viewModel);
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