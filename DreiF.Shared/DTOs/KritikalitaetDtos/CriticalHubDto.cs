namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.KritikalitaetDtos;

public class CriticalHubDto
{
    public Guid AssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Kritikalitaet { get; set; } = string.Empty;
    public long DirectUsers { get; set; }
    public long BlastRadiusUsers { get; set; }
    public int ImpactSystemCount { get; set; }
    public double GlobalImpactPercent { get; set; }
}