namespace DreiF.ImpactAnalyzer.Api.Domain.Common;

public abstract class BaseEntity
{
    public DateTime CreatedAt { get; set;} = DateTime.UtcNow;
    public DateTime? ModifiedAt { get; set;} 
    
    // -- phục vụ cho soft delete -- //
    public DateTime? DeletedAt { get; set;}
    public bool IsDeleted { get; set; }  = false;
    public void MarkAsDeleted()
    {
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }

    // Tiện tay làm luôn hàm khôi phục (nếu sau này cần)
    public void UndoDeletion()
    {
        IsDeleted = false;
        DeletedAt = null;
    }
}