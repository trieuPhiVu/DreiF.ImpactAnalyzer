namespace DreiF.ImpactAnalyzer.Api.Application.Interfaces;

public interface IUnitOfWork
{
    Task<int>  SaveChangesAsync(CancellationToken cancellationToken = default);
}