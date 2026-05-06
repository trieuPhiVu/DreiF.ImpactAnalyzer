using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Infrastructure.Data.DbContext;

namespace DreiF.ImpactAnalyzer.Api.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ImpactAnalyzerDbContext _dbContext;

    public UnitOfWork(ImpactAnalyzerDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
}