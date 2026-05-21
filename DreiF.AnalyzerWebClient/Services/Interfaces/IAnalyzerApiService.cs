using DreiF.ImpactAnalyzer.Api.Application.DTOs.KritikalitaetDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;
using DreiF.ImpactAnalyzer.Api.Application.Enums;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using DreiF.Shared.Results;

namespace DreiF.AnalyzerWebClient.Services.Interfaces;

public interface IAnalyzerApiService
{
    Task<Result<ImpactAnalysisReportDto>> GetImpactAnalysisAsync(
        Guid Id,
        AnalysisDirection direction = AnalysisDirection.Downstream,
        GraphViewStrategy strategy = GraphViewStrategy.ByBlastRadius,
        CancellationToken ct = default);
    Task<Result<List<CriticalHubDto>>>  GetCriticalHubsAsync(int topN, CancellationToken ct);
    Task<Result<ArchitecturalAuditReportDto>> AuditArchitecturalLoopsAsync(CancellationToken ct);
}