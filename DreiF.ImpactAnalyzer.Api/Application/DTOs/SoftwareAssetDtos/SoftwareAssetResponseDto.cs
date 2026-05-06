namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;

public class SoftwareAssetResponseDto
{
    public Guid Id { get; init; }
    public string Bezeichnung { get; init; } = string.Empty;
    public string Typ { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string Kritikalitaet { get; init; } = string.Empty;
    public int BetroffeneNutzerZahl { get; init; } 
}