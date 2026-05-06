namespace DreiF.ImpactAnalyzer.Api.Domain.Common;

public abstract class BaseEntity
{
    public DateTime CreatedAt { get; set;} = DateTime.UtcNow;
    public DateTime? ModifiedAt { get; set;} 
}