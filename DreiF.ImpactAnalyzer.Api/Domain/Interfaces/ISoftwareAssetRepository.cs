using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;

namespace DreiF.ImpactAnalyzer.Api.Domain.Interfaces;

public interface ISoftwareAssetRepository
{
    // Lấy thông tin cơ bản dùng cho CRUD
    Task<Result<SoftwareAsset>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    // Lấy Asset kèm theo toàn bộ Depencencies của nó (dùng cho DFS)
    Task<Result<SoftwareAsset>> GetWithDependenciesAsync(Guid id, CancellationToken cancellationToken = default);
    // Lấy tất cả để làm danh sách
    Task<Result<IEnumerable<SoftwareAsset>>> GetAllAsync(CancellationToken cancellationToken = default);
    // Các hàm thay đổi trạng thái (thao tác trên RAM nên không cần async)
    void Update(SoftwareAsset asset);
    void Add(SoftwareAsset asset);
    void Delete(SoftwareAsset asset);
}