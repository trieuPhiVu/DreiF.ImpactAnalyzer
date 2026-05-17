using DreiF.ImpactAnalyzer.Api.Application.DTOs.KritikalitaetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Enums;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Responses;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DreiF.ImpactAnalyzer.Api.Controllers;

[ApiController]
[Route("api/v1/analysis")]
public class AnalysisController : ApiController
{
    private readonly ISoftwareAssetService _softwareAssetService;

    public AnalysisController(ISoftwareAssetService softwareAssetService)
    {
        _softwareAssetService = softwareAssetService;
    }
    /// <summary>
    /// Xuất báo cáo phân tích ảnh hưởng (Impact Analysis) kèm sơ đồ Mermaid
    /// </summary>
    /// <param name="id">ID của Asset gốc làm tâm chấn</param>
    /// <param name="direction">Upstream (Ai gọi nó) hoặc Downstream (Nó gọi ai)</param>
    /// <param name="strategy">Chiến lược vẽ nhóm (BlastRadius, SystemGroup, Kritikalitaet)</param>
    [HttpGet("impact/{id:guid}")]
    public async Task<IActionResult> GetImpactAnalysisAsync(
        [FromRoute] Guid id,
        [FromQuery] AnalysisDirection direction = AnalysisDirection.Downstream,
        [FromQuery] GraphViewStrategy strategy = GraphViewStrategy.ByBlastRadius,
        CancellationToken ct = default)
    {
        // Nhờ 2 cái default value ở Query, Frontend gọi /impact/{id} không thôi 
        // nó sẽ tự hiểu là lấy Downstream + gom nhóm theo Bán kính (Blast Radius).
        var result = await _softwareAssetService.ImpactAnalysisAsync(id, direction, strategy, ct);

        // Gọi hàm của Base Controller -> Tự trả về 200 OK + vỏ bọc ApiResponse
        return HandleResult(result);
    }
    /// <summary>
    /// UC3: Quét Radar toàn bộ DB để tìm lỗi kiến trúc (Technical Debt - Circular Dependencies)
    /// </summary>
    /// <param name="ct">Cancellation Token</param>
    /// <returns>Danh sách các vòng lặp bị bắt quả tang kèm chi tiết từng cạnh</returns>
    [HttpGet("circular")]
    public async Task<IActionResult> AuditArchitecturalLoopsAsync(CancellationToken ct = default)
    {
        // Kích hoạt máy quét Rada dưới tầng Service
        var result = await _softwareAssetService.AuditArchitecturalLoopsAsync(ct);

        // Bọc vỏ ApiResponse (tự bắt lỗi 400/404/500 nếu có)
        return HandleResult(result);
    }
    /// <summary>
    /// Lấy danh sách Top các hệ thống cốt lõi có bán kính rủi ro lớn nhất (Critical Hubs)
    /// </summary>
    /// <param name="topN">Số lượng Top Hubs muốn lấy (Mặc định: 10)</param>
    /// <param name="ct">Cancellation Token</param>
    [HttpGet("top-risks")]
    [ProducesResponseType(typeof(ApiResponse<List<CriticalHubDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetTopCriticalHubsAsync([FromQuery] int topN = 10, CancellationToken ct = default)
    {
        // Đảm bảo không ai truyền số âm vô phá hệ thống
        var safeTopN = topN > 0 ? topN : 10;

        // Kích hoạt máy quét Rada dưới tầng Service
        var result = await _softwareAssetService.GetCriticalHubsAsync(safeTopN, ct);

        // Bọc vỏ ApiResponse (tự bắt lỗi 400/404/500 nếu có)
        return HandleResult(result);
    }
}