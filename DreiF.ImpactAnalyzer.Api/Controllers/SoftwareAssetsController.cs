using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using Microsoft.AspNetCore.Mvc;

namespace DreiF.ImpactAnalyzer.Api.Controllers;

[ApiController]
[Route("api/v1/software-assets")]
public class SoftwareAssetsController : ControllerBase
{
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetsController(ISoftwareAssetService service)
    {
        _service = service;
    }

    [HttpGet($"{{id:guid}}")]
    public async Task<IActionResult> GetAssetDetailsByIdAsync(Guid id)
    {
        var assetResponseDto = await _service.GetAssetDetailsByIdAsync(id);
        if (!assetResponseDto.IsSuccess)
        {
            if (assetResponseDto.ErrorInfo == AssetErrors.InvalidId)
            {
                return BadRequest(new { error = assetResponseDto.ErrorInfo });
            }
            else if(assetResponseDto.ErrorInfo == AssetErrors.NotFound)
            {
                return NotFound(new { error = assetResponseDto.ErrorInfo });
            }
        }
        return Ok(assetResponseDto.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAssetsAsync()
    {
        var assetResponses = await _service.GetAllAssetsAsync();
        return Ok(assetResponses.Value!.ToList());
    }
}