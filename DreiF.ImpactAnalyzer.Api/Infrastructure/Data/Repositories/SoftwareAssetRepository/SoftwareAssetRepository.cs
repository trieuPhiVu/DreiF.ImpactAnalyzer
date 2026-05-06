using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;
using DreiF.ImpactAnalyzer.Api.Infrastructure.Data.DbContext;
using Microsoft.EntityFrameworkCore;

namespace DreiF.ImpactAnalyzer.Api.Infrastructure.Data.Repositories.SoftwareAssetRepository;

public class SoftwareAssetRepository : ISoftwareAssetRepository
{
    private readonly ImpactAnalyzerDbContext _dbContext;

    public SoftwareAssetRepository(ImpactAnalyzerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<SoftwareAsset>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var asset = await _dbContext.SoftwareAssets
            .AsNoTracking()
            .Include(s => s.AusgehendeAbhaengigkeiten)
            .ThenInclude(d => d.ZielAsset)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (asset == null)
        {
            return Result<SoftwareAsset>.Failure(AssetErrors.NotFound);
        }
        return Result<SoftwareAsset>.Success(asset);
    }
    
    public async Task<Result<IEnumerable<SoftwareAsset>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var assets = await _dbContext.SoftwareAssets
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        return Result<IEnumerable<SoftwareAsset>>.Success(assets);
    }

    public Task<Result<SoftwareAsset>> GetWithDependenciesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
    public void Update(SoftwareAsset asset)
    {
        throw new NotImplementedException();
    }

    public void Add(SoftwareAsset asset)
    {
        throw new NotImplementedException();
    }

    public void Delete(SoftwareAsset asset)
    {
        throw new NotImplementedException();
    }
}