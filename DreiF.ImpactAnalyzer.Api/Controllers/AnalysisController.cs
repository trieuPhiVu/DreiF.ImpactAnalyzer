using DreiF.ImpactAnalyzer.Api.Application.Enums;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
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
    
}