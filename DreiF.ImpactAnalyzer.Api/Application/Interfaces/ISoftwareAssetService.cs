using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.KritikalitaetDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Enums;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using DreiF.Shared.Results;

namespace DreiF.ImpactAnalyzer.Api.Application.Interfaces;

public interface ISoftwareAssetService
{
    Task<Result<SoftwareAssetDetailDto>> GetAssetDetailsByIdAsync(Guid id);

    Task<Result<List<SoftwareAssetResponseDto>>>
        GetAllAssetsAsync(AssetFilterDto filter);

    Task<Result<Guid>> CreateAssetAsync(CreateSoftwareAssetRequest request, CancellationToken cancellationToken);
    Task<Result> UpdateAssetAsync(UpdateSoftwareAssetRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAssetAsync(Guid id, CancellationToken cancellationToken);
    // -- Engine xử lý đệ quy để tìm phụ thuộc giữa các thành phần -- //
    Task<Result<ImpactAnalysisReportDto>> ImpactAnalysisAsync(Guid quellAssetId, AnalysisDirection direction, GraphViewStrategy strategy ,CancellationToken cancellationToken);
    Task<Result<DependencyEdgeDto>> CreateDependencyAsync(CreateDependencyRequest dto, CancellationToken ct);
    Task<Result> DeleteDependencyAsync(Guid quellId, Guid zielId, CancellationToken ct);
    Task<Result<ArchitecturalAuditReportDto>> AuditArchitecturalLoopsAsync(CancellationToken ct);
    Task<Result<List<CriticalHubDto>>> GetCriticalHubsAsync(int topN, CancellationToken ct);
}