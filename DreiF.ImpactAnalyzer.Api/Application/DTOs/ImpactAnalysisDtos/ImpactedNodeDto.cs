using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;

public class ImpactedNodeDto
{
    public Guid AssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string SystemGruppe { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Kritikalitaet { get; set; } = string.Empty;
    public int BetroffeneNutzerZahl { get; set; }
    public string Kundensegment { get; set; } = string.Empty;
    public string Verantwortlicher { get; set; } = string.Empty;
    public string VerantwortlicherEmail { get; set; } = string.Empty;
    
    // -- Thuộc tính đệ quy: Thằng này nằm ở F mấy so với thằng gốc -- //
    public int DepthLevvel { get; set; }
}