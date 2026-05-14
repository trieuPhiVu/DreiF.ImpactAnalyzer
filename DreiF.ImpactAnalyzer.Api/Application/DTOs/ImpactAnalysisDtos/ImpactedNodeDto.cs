using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;

public class ImpactedNodeDto
{
    public Guid AssetId { get; set; }
    public string AssetName { get; set; }
    public AssetTyp Type { get; set; }
    public string Verantwortlicher { get; set; }
    public string VerantwortlicherEmail { get; set; }
    
    // -- Thuộc tính đệ quy: Thằng này nằm ở F mấy so với thằng gốc -- //
    public int DepthLevvel { get; set; }
}