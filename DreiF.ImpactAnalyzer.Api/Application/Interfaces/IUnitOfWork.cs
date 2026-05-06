using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;

namespace DreiF.ImpactAnalyzer.Api.Application.Interfaces;

public interface IUnitOfWork
{
    ISoftwareAssetRepository SoftwareAssetRepository { get; }
    Task<int>  SaveChangesAsync(CancellationToken cancellationToken = default);
}