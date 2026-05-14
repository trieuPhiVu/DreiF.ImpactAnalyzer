using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;

public class ImpactAnalysisReportDto
{
    public Guid RootAssetId { get; set; } 
    public AnalysisDirection AnalysisDirection { get; set; }
    // -- Các chỉ số tổng quan để vẽ lên dashboard tương lai -- //
    public int TotalAffectedNodes => Nodes.Count;
    public int MaxDepthLevel { get; set; }
    
    // -- Cờ cảnh báo -- //
    public bool HasCircularDependency { get; set; }
    public string RiskLevel { get; set; }
    
    // -- Dữ liệu chi tiết cho UI dạng bảng -- //
    public List<ImpactedNodeDto> Nodes { get; set; } = new List<ImpactedNodeDto>();
    // -- Dữ liệu chi tiết cho mermaid.js -- //
    public List<DependencyEdgeDto>  Edges { get; set; } = new List<DependencyEdgeDto>();
    public int TotalAffectedUsers => Nodes.Sum(n => n.BetroffeneNutzerZahl);
    public bool HasCriticalImpact => Nodes.Any(n => n.Kritikalitaet == nameof(AssetKritikalitaet.Kritisch));
}