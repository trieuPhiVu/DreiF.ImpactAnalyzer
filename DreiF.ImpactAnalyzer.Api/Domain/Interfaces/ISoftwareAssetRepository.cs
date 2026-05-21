using DreiF.ImpactAnalyzer.Api.Domain.Common;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.Shared.Results;

namespace DreiF.ImpactAnalyzer.Api.Domain.Interfaces;

public interface ISoftwareAssetRepository
{
    // Lấy thông tin cơ bản dùng cho CRUD
    Task<Result<SoftwareAsset>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<SoftwareAsset>> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    // Lấy Asset kèm theo toàn bộ Depencencies của nó (dùng cho Update thông tin Asset kèm theo thiết lập phụ thuộc mới)
    Task<Result<SoftwareAsset>> GetByIdWithDependenciesAsync(Guid id, CancellationToken cancellationToken = default);
    // Lấy tất cả để làm danh sách
    Task<Result<IEnumerable<SoftwareAsset>>> GetAllAsync(AssetFilterCriteria criteria, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<SoftwareAsset>>> GetAllAsync(CancellationToken cancellationToken = default);
    // Các hàm thay đổi trạng thái (thao tác trên RAM nên không cần async)
    Result Add(SoftwareAsset asset);
    Result Delete(SoftwareAsset asset);
    // Hàm kiểm tra Asset co tồn tại trong hệ thống không
    Task<Result<bool>> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    // Hàm thêm danh sách các Asset phụ thuộc.
    Result AddDependencies(IEnumerable<AssetAbhaengigkeit> dependencies);
    Result RemoveDependencies(IEnumerable<AssetAbhaengigkeit> dependencies);

    Task<Result> HasEingehendeDependenciesAsync(Guid id,
        CancellationToken cancellationToken = default);
    Task<Result<SoftwareAsset>> GetByIdWithDeletedAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<List<AssetAbhaengigkeit>>> GetAllDependencyGraphDataAsync(CancellationToken cancellationToken = default);
    Result AddDependency(AssetAbhaengigkeit dependency);
    Result RemoveDependency(AssetAbhaengigkeit dependency);
    Task<Result<AssetAbhaengigkeit>> GetDependencyAsync(Guid quellId, Guid zielId, CancellationToken cancellationToken = default);
}