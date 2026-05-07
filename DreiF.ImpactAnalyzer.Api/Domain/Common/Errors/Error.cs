namespace DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;

public record Error(string Code, string Description)
{
    public static readonly Error None = new(string.Empty, string.Empty);
    public static readonly Error NotFound = new("400", "Khoong");
    public static readonly Error InvalidId = new("Error.InvalidId", "Id không hợp lệ");
    public static readonly Error ValidationFailed = new ("Error.ValidationFailed", "Dữ liệu đầu vào không hợp lệ");
}

public static class AssetErrors
{
    public static Error NotFound = new("Asset.NotFound", "Asset không tồn tại trong hệ thống.");
}