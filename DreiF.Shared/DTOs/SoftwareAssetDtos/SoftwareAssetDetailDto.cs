namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;

public class SoftwareAssetDetailDto : SoftwareAssetResponseDto
{
    // thông tin phân lọoại chi tiết hơn
    public string SystemGruppe { get; init; } = string.Empty;
    // quản lý & liên hệ
    public string Verantwortlicher { get; init; } = string.Empty;
    public string VerantwortlicherEmail { get; init; } = string.Empty;
    // kỷ thuật và audit 
    public string TechnischerPfad { get; init; } = string.Empty;
    public DateTime? LastAuditDate { get; init; }
    // Đồ thị: các thằng mà nó phụ thuộc trực tiếp
    public List<DependencyDto>  Dependencies { get; init; } = new List<DependencyDto>();
}