using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Responses;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using Microsoft.AspNetCore.Mvc;

namespace DreiF.ImpactAnalyzer.Api.Controllers;

[ApiController]
[Route("api/v1/software-assets")]
public class SoftwareAssetsController : ApiController
{
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetsController(ISoftwareAssetService service)
    {
        _service = service;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAssetDetailsByIdAsync(Guid id)
    {
        var assetResponseDto = await _service.GetAssetDetailsByIdAsync(id);
        return HandleResult(assetResponseDto);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAssetsAsync([FromQuery] AssetFilterDto filter)
    {
        var assetResponses = await _service.GetAllAssetsAsync(filter);
        return HandleResult(assetResponses);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAssetAsync([FromBody] CreateSoftwareAssetRequest dto, CancellationToken ct)
    {
        var assetResponse = await _service.CreateAssetAsync(dto, ct);
        // Nếu ông muốn trả về 201 Created (Đúng chuẩn REST)
        if (assetResponse.IsSuccess)
        {
            return CreatedAtAction(
                nameof(GetAssetDetailsByIdAsync),
                new { id = assetResponse.Value },
                ApiResponse<Guid>.Success(assetResponse.Value!));
        }

        return HandleCreatedResult(assetResponse);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAssetAsync(Guid id, [FromBody] UpdateSoftwareAssetRequest dto,
        CancellationToken ct)
    {
        if (id != dto.Id) return BadRequest(ApiResponse.Failure(AssetErrors.InvalidId));
        var assetResponse = await _service.UpdateAssetAsync(dto, ct);
        return HandleResult(assetResponse);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAssetAsync(Guid id, CancellationToken ct)
    {
        var assetResponse = await _service.DeleteAssetAsync(id, ct);
        return HandleResult(assetResponse);
    }

    [HttpPost("/api/v1/dependencies")]
    public async Task<IActionResult> CreateDependenciesAsync([FromBody] CreateDependencyRequest dto,
        CancellationToken ct)
    {
        var edgeResult = await _service.CreateDependencyAsync(dto, ct);

        return HandleCreatedResult(edgeResult);
    }

    [HttpDelete("/api/v1/dependencies")]
    public async Task<IActionResult> DeleteDependenciesAsync(
        [FromQuery] Guid quellId,
        [FromQuery] Guid zielId,
        CancellationToken ct)
    {
        var deleteResult = await _service.DeleteDependencyAsync(quellId, zielId, ct);
        return HandleResult(deleteResult);
    }
}