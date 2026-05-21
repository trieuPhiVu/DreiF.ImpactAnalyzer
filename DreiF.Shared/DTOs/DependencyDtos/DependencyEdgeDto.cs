namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;

public class DependencyEdgeDto
{
    public Guid QuellAssetId { get; set; }
    public string QuellAssetName { get; set; } = string.Empty;
    public Guid ZielAssetId { get; set; }
    public string ZielAssetName { get; set; } = String.Empty;
    public string Nutzungskontext { get; set; } = string.Empty;
    public bool IstKritisch { get; set; }
}