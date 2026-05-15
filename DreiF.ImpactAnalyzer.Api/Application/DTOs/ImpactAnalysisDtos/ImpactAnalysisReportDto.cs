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
    public string RiskLevel { get; set; } = string.Empty;

    // -- Dữ liệu chi tiết cho UI dạng bảng -- //
    public List<ImpactedNodeDto> Nodes { get; set; } = new List<ImpactedNodeDto>();

    // -- Dữ liệu chi tiết cho mermaid.js -- //
    public List<DependencyEdgeDto> Edges { get; set; } = new List<DependencyEdgeDto>();
    public int TotalAffectedUsers => Nodes.Sum(n => n.BetroffeneNutzerZahl);
    public bool HasCriticalImpact => Nodes.Any(n => n.Kritikalitaet == nameof(AssetKritikalitaet.Kritisch));
    public string MermaidMarkup { get; set; } = string.Empty;

    // ==========================================
    // 2. LOGIC ĐÁNH GIÁ RỦI RO TỰ ĐỘNG
    // ==========================================
    public void UpdateSummary()
    {
        // Cập nhật độ sâu lớn nhất dựa trên danh sách Nodes
        if (Nodes.Any())
        {
            MaxDepthLevel = Nodes.Max(n => n.DepthLevel); 
        }
        else
        {
            MaxDepthLevel = 0;
            RiskLevel = "Gering";
            return; // Khỏi tính tiếp nếu không có node nào bị ảnh hưởng
        }

        // --- Ma trận tính điểm rủi ro (Risikomatrix) ---
        
        // Mức 1: Báo động đỏ (Kritisch)
        if (HasCriticalImpact || HasCircularDependency || TotalAffectedUsers >= 1000)
        {
            RiskLevel = "Kritisch";
        }
        // Mức 2: Nguy cơ cao (Hoch)
        else if (Nodes.Any(n => n.Kritikalitaet == nameof(AssetKritikalitaet.Hoch)) || MaxDepthLevel >= 3 || TotalAffectedNodes >= 10)
        {
            RiskLevel = "Hoch";
        }
        // Mức 3: Trung bình (Mittel)
        else if (MaxDepthLevel == 2 || TotalAffectedNodes >= 5)
        {
            RiskLevel = "Mittel";
        }
        // Mức 4: Thấp (Gering)
        else
        {
            RiskLevel = "Gering";
        }
    }
}