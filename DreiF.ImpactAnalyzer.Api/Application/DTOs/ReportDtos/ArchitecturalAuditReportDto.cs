namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;

public class ArchitecturalAuditReportDto
{
    public int TotalNodesScanned { get; set; }
    public int TotalCyclesFound { get; set; }
    public List<CycleDetailsDto> DetectedCycles { get; set; } = new();
    public DateTime ScannedAt { get; set; } = DateTime.UtcNow;
}