using DreiF.ImpactAnalyzer.Api.Application.DTOs.KritikalitaetDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;

namespace DreiF.AnalyzerWebClient.Models;

public class ImpactAnalyzerDashboardViewModel
{
    public string AssetId { get; set; } = string.Empty;
    // --- 2. Dành cho 3 khu vực hiển thị chính từ 3 hàm API ---
    public ImpactAnalysisReportDto? ImpactReport { get; set; }
    public ArchitecturalAuditReportDto? LoopAuditReport { get; set; }
    public List<CriticalHubDto> TopRisks { get; set; } = new();

    // --- 3. Dữ liệu đã chế biến sẵn cho UI (Đỡ bắt View phải tính toán) ---
    public bool HasCriticalAlerts => LoopAuditReport?.TotalCyclesFound > 0;
    public string MermaidMarkup { get; set; } = string.Empty;
    
    // Tính phần trăm nguy hiểm để View chỉ việc gắn vào width của Progress Bar
    public string GetProgressWidth(long blastRadiusUsers)
    {
        if (ImpactReport?.TotalAffectedUsers == 0) return "0%";
        var percent = (double)blastRadiusUsers / ImpactReport!.TotalAffectedUsers * 100;
        return $"{Math.Min(100, Math.Round(percent, 1))}%";
    }
    // Helper: Định dạng số lượng User (VD: 24500 -> "24.5K") cho đúng template UI của anh
    public string FormatUserCount(int userCount)
    {
        if (userCount >= 1000)
        {
            return $"{userCount / 1000.0:F1}K";
        }
        return userCount.ToString();
    }

    public bool HasData => ImpactReport != null;
}