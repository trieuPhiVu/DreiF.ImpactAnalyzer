namespace DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;

public record Error(string Code, string Description)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NullValue = new("General.NullValue", "Giá trị cung cấp không được để trống.");
    
    // Lỗi chung cho các trường hợp Validation xịt
    public static readonly Error ValidationFailed = new("General.ValidationFailed", "Dữ liệu đầu vào không hợp lệ.");
    
    // Lỗi chung cho hệ thống
    public static readonly Error InternalServerError = new("General.InternalServerError", "Có lỗi hệ thống xảy ra, vui lòng thử lại sau.");
    
    // --- CÁC LỖI KHI CLIENT GỌI QUA MẠNG (HTTP) --- //
    // 
    // Lỗi do Timeout hoặc bị hủy kết nối (TaskCanceledException)
    public static readonly Error Timeout = new("Network.Timeout", "Hết thời gian chờ kết nối hoặc yêu cầu bị hủy.");
    
    // Lỗi do rớt mạng, sập server, sai URL (HttpRequestException)
    public static readonly Error ConnectionFailed = new("Network.Connection", "Lỗi đường truyền hoặc máy chủ không phản hồi.");
    
    // Lỗi do API trả về rác, HTML báo lỗi thay vì JSON (JsonException)
    public static readonly Error InvalidResponse = new("Network.Parse", "Dữ liệu trả về từ máy chủ không hợp lệ.");
}

public static class AssetErrors
{
    // 404 Not Found
    public static readonly Error NotFound = new("Asset.NotFound", "Asset không tồn tại trong hệ thống.");
    
    // 400 Bad Request
    public static readonly Error InvalidId = new("Asset.InvalidId", "Asset ID không hợp lệ.");
    
    // 409 Conflict (Nghiệp vụ xung đột)
    public static readonly Error AlreadyDeleted = new("Asset.AlreadyDeleted", "Asset đã bị xóa, không thể tiếp tục thao tác.");
    public static readonly Error HasEingehendeDependencies = new("Asset.HasEingehendeDependencies", "Asset này vẫn còn bị phụ thuộc bởi Asset khác, không được phép xóa.");
}

public static class AssetAbhaengigkeitenErrors
{
    public static readonly Error NotFound = new("Dependency.NotFound", "Liên kết phụ thuộc giữa hai Asset này không tồn tại.");
    // 503 Service Unavailable hoặc 500
    public static readonly Error AnalysisDataUnavailable = new("Dependency.AnalysisDataUnavailable", "Không thể tải dữ liệu mạng lưới phụ thuộc. Vui lòng kiểm tra kết nối Database.");
    
    // 409 Conflict
    public static readonly Error CircularDependency = new("Dependency.Circular", "Không thể thiết lập liên kết vì sẽ tạo ra vòng lặp vô tận.");
    
    // 400 Bad Request
    public static readonly Error SelfReferenceUnavailable = new("Dependency.SelfReference", "Không được phép tự tạo liên kết với chính mình.");
}