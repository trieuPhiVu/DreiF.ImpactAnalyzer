using DreiF.ImpactAnalyzer.Api.Domain.Common;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;
using DreiF.ImpactAnalyzer.Api.Infrastructure.Data.DbContext;
using DreiF.Shared.Results;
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

    public async Task<Result<IEnumerable<SoftwareAsset>>> GetAllAsync(AssetFilterCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.SoftwareAssets
            .AsNoTracking();
        if (!string.IsNullOrWhiteSpace(criteria.Bezeichnung))
        {
            query = query.Where(s => s.Bezeichnung.Contains(criteria.Bezeichnung));
        }

        if (criteria.Typ.HasValue)
        {
            query = query.Where(s => s.Typ == criteria.Typ.Value);
        }

        if (criteria.Status.HasValue)
        {
            query = query.Where(s => s.Status == criteria.Status.Value);
        }

        if (criteria.Kritikalitaet.HasValue)
        {
            query = query.Where(s => s.Kritikalitaet == criteria.Kritikalitaet.Value);
        }

        if (!string.IsNullOrEmpty(criteria.SystemGruppe))
        {
            query = query.Where(s => s.SystemGruppe.Contains(criteria.SystemGruppe));
        }

        if (!string.IsNullOrEmpty(criteria.VerantwortlicherEmail))
        {
            query = query.Where(s => s.VerantwortlicherEmail == criteria.VerantwortlicherEmail);
        }

        if (criteria.AuditBeforeDate.HasValue)
        {
            query = query.Where(s => s.LastAuditDate <= criteria.AuditBeforeDate.Value);
        }

        if (criteria.MinBetroffeneNutzer.HasValue)
        {
            query = query.Where(s => s.BetroffeneNutzerZahl >= criteria.MinBetroffeneNutzer.Value);
        }

        query = query.OrderBy(s => s.Bezeichnung);
        var assets = await query.ToListAsync(cancellationToken);
        return Result<IEnumerable<SoftwareAsset>>.Success(assets);
    }

    public async Task<Result<IEnumerable<SoftwareAsset>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var assets =  await _dbContext.SoftwareAssets.AsNoTracking().ToListAsync(cancellationToken);
        return Result<IEnumerable<SoftwareAsset>>.Success(assets);
    }

    public async Task<Result<SoftwareAsset>> GetByIdWithDependenciesAsync(Guid id,
        CancellationToken cancellationToken = default)
    {
        var asset = await _dbContext.SoftwareAssets
            .Include(s => s.AusgehendeAbhaengigkeiten)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (asset == null)
        {
            return Result<SoftwareAsset>.Failure(AssetErrors.NotFound);
        }

        return Result<SoftwareAsset>.Success(asset);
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
            .AnyAsync(s => s.Id == id, cancellationToken);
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

    public async Task<Result> HasEingehendeDependenciesAsync(Guid id,
        CancellationToken cancellationToken = default)
    {
        var result = await _dbContext.AssetAbhaengigkeiten.AnyAsync(a => a.ZielAssetId == id, cancellationToken);
        if (!result)
            return Result.Failure(AssetErrors.HasEingehendeDependencies);

        return Result.Success();
    }

    public async Task<Result<SoftwareAsset>> GetByIdWithDeletedAsync(Guid id,
        CancellationToken cancellationToken = default)
    {
        var asset = await _dbContext.SoftwareAssets.IgnoreQueryFilters()
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        if (asset == null)
        {
            return Result<SoftwareAsset>.Failure(AssetErrors.NotFound);
        }

        return Result<SoftwareAsset>.Success(asset);
    }

    public async Task<Result<List<AssetAbhaengigkeit>>> GetAllDependencyGraphDataAsync(
        CancellationToken cancellationToken = default)
    {
        // -- Lấy toàn bộ dữ liệu lên RAM tránh Bug N+1 query -- //
        var dependencies = await _dbContext.AssetAbhaengigkeiten
            .Include(a => a.QuellAsset)
            .Include(a => a.ZielAsset)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        return Result<List<AssetAbhaengigkeit>>.Success(dependencies);
    }

    public Result AddDependency(AssetAbhaengigkeit dependency)
    {
        _dbContext.AssetAbhaengigkeiten.Add(dependency);
        return Result.Success();
    }

    public Result RemoveDependency(AssetAbhaengigkeit dependency)
    {
        _dbContext.AssetAbhaengigkeiten.Remove(dependency);
        return Result.Success();
    }

    public async Task<Result<AssetAbhaengigkeit>> GetDependencyAsync(Guid quellId, Guid zielId,
        CancellationToken cancellationToken = default)
    {
        var dependency =
            await _dbContext.AssetAbhaengigkeiten.Where(a => a.QuellAssetId == quellId && a.ZielAssetId == zielId)
                .FirstOrDefaultAsync(cancellationToken);
        if (dependency == null)
        {
            return Result<AssetAbhaengigkeit>.Failure(AssetAbhaengigkeitenErrors.NotFound);
        }

        return Result<AssetAbhaengigkeit>.Success(dependency);
    }
}