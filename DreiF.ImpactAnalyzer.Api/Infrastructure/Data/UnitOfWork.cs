using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;
using DreiF.ImpactAnalyzer.Api.Infrastructure.Data.DbContext;
using DreiF.ImpactAnalyzer.Api.Infrastructure.Data.Repositories.SoftwareAssetRepository;

namespace DreiF.ImpactAnalyzer.Api.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ImpactAnalyzerDbContext _dbContext;

    public ISoftwareAssetRepository SoftwareAssetRepository { get; init; }
    public UnitOfWork(ImpactAnalyzerDbContext dbContext)
    {
        _dbContext = dbContext;
        SoftwareAssetRepository = new SoftwareAssetRepository(dbContext);
    }


    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}