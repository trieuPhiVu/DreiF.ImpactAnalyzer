namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;

public class DependencyEdgeDto
{
    public Guid QuellAssetId { get; set; }
    public string QuellAssetName { get; set; }
    public Guid ZielAssetId { get; set; }
    public string ZielAssetName { get; set; }
}