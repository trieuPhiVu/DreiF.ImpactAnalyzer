namespace DreiF.ImpactAnalyzer.Api.Domain.Common;

public abstract class BaseEntity
{
    protected DateTime CreatedAt { get; set;} = DateTime.UtcNow;
    protected DateTime? ModifiedAt { get; set;} 
}