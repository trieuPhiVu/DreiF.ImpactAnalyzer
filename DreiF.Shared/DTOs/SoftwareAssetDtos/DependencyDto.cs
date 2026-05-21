namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;

public class DependencyDto
{
    // -- Vì đây là danh sách những thứ tôi (Asset) phụ thuộc vào -- //
    // -- Nên Id này là của thằng đích Ziel Asset -- //
    public Guid ZielAssetId { get; init; }
    public string ZielAssetName { get; init; } =  string.Empty;
    public string Nutzungskontext { get; init; } =  string.Empty;
    public bool IstKritisch { get; init; }
}