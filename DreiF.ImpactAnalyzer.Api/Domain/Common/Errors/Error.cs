namespace DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;

public record Error(string Code, string Description)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("Error.NullValue", "Giá trị cung cấp không được để trống.");
    
    // Lỗi chung cho các trường hợp Validation xịt (400 Bad Request)
    public static readonly Error ValidationFailed = new("General.ValidationFailed", "Dữ liệu đầu vào không hợp lệ.");
    
    // Lỗi chung cho hệ thống (500 Internal Server Error)
    public static readonly Error InternalServerError = new("General.InternalServer", "Có lỗi hệ thống xảy ra, vui lòng thử lại sau.");
}

public static class AssetErrors
{
    // 404 Not Found
    public static readonly Error NotFound = new("Asset.NotFound", "Asset không tồn tại trong hệ thống.");
    public static readonly Error InvalidId = new("Asset.InvalidId", "Asset id không hợp lệ");
    
    // 409 Conflict hoặc 422 Unprocessable Entity
    public static readonly Error CircularDependency = new("Asset.CircularDependency", "Không thể thiết lập liên kết vì sẽ tạo ra vòng lặp vô tận.");
    
    // Lỗi logic nghiệp vụ khác (ví dụ: Asset đã bị xóa)
    public static readonly Error AlreadyArchived = new("Asset.AlreadyArchived", "Asset này đã được lưu trữ, không thể chỉnh sửa.");
    
    // Lỗi logic nghiệp vụ khi còn phụ thuộc hướng trong không được xoa
    public static readonly Error HasEingehendeDependencies = new("Asset.HasEingehendeDependencies",
        "Asset này vẫn còn những thằng khác đang sử dụng không được phép xóa.");

    public static readonly Error
        AlreadyDeleted = new("Asset.AlreadyDeleted", "Asset đã bị xóa không thể tiếp tục xóa.");
}

public static class AssetAbhaengigkeitenErrors
{
    public static readonly Error AnalysisDataUnavailable = new Error(
        "AssetAbhaengigkeitenErrors.FetchFailed",
        "Không thể tải dữ liệu mạng lưới phụ thuộc để tiến hành phân tích. Vui lòng kiểm tra kết nối Database.");
    // 409 Conflict hoặc 422 Unprocessable Entity
    public static readonly Error CircularDependency = new("Asset.CircularDependency", "Không thể thiết lập liên kết vì sẽ tạo ra vòng lặp vô tận.");

    public static readonly Error SelfReferenceUnavailable = new Error(
        "AssetAbhaengigkeitenErrors.SelfReferenceFailed",
        "Không được phép tự gọi chính nó");
}