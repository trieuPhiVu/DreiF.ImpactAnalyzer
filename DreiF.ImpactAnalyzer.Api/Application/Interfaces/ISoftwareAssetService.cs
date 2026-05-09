using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;

namespace DreiF.ImpactAnalyzer.Api.Application.Interfaces;

public interface ISoftwareAssetService
{
    Task<Result<SoftwareAssetDetailDto>> GetAssetDetailsByIdAsync(Guid id);

    Task<Result<List<SoftwareAssetResponseDto>>>
        GetAllAssetsAsync(AssetFilterDto filter);

    Task<Result<Guid>> CreateAssetAsync(CreateSoftwareAssetRequest request, CancellationToken cancellationToken);
    Task<Result> UpdateAssetAsync(UpdateSoftwareAssetRequest request, CancellationToken cancellationToken);
    Task<Result> DeleteAssetAsync(Guid id, CancellationToken cancellationToken);
}