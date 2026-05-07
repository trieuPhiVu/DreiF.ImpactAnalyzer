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
        var asset = await _dbContext.SoftwareAssets.FindAsync([id], cancellationToken);
        if (asset == null)
        {
            return Result<SoftwareAsset>.Failure(AssetErrors.NotFound);
        }
        return Result<SoftwareAsset>.Success(asset);
    }
    public async Task<Result<SoftwareAsset>> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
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

    public async Task<Result<SoftwareAsset>> GetByIdWithDependenciesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var asset = await _dbContext.SoftwareAssets
            .Include(s=>s.AusgehendeAbhaengigkeiten)
            .FirstOrDefaultAsync(s=>s.Id == id, cancellationToken);
        if (asset == null)
        {
            return Result<SoftwareAsset>.Failure(AssetErrors.NotFound);
        }
        return Result<SoftwareAsset>.Success(asset);
    }
    public Result Update(SoftwareAsset asset)
    {
        _dbContext.SoftwareAssets.Update(asset);
        return Result.Success();
    }

    public Result Add(SoftwareAsset asset)
    {
        _dbContext.SoftwareAssets.Add(asset);
        return Result.Success();
    }

    public Result Delete(SoftwareAsset asset)
    {
        _dbContext.SoftwareAssets.Remove(asset);
        return Result.Success();
    }

    public async Task<Result<bool>> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var exists = await _dbContext.SoftwareAssets
            .AnyAsync(s=>s.Id == id, cancellationToken);
        return Result<bool>.Success(exists);
    }

    public Result AddDependencies(IEnumerable<AssetAbhaengigkeit> dependencies)
    {
        _dbContext.Set<AssetAbhaengigkeit>().AddRange(dependencies);
        return Result.Success();
    }

    public Result RemoveDependencies(IEnumerable<AssetAbhaengigkeit> dependencies)
    {
        _dbContext.Set<AssetAbhaengigkeit>().RemoveRange(dependencies);
        return Result.Success();
    }
}