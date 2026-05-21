using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Responses;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.Shared.Results;
using Microsoft.AspNetCore.Components.Forms.Mapping;
using Microsoft.AspNetCore.Mvc;

namespace DreiF.ImpactAnalyzer.Api.Controllers;

[ApiController]
public abstract class ApiController : ControllerBase
{
    // 1. Xử lý thành công chung chung (Dùng cho Update, Delete)
    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
        {
            return Ok(ApiResponse.Success());
        }

        return MapError(result);
    }

    // 2. Xử lý thành công CÓ trả về Data (Dùng cho GET) -> 200 OK
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(ApiResponse<T>.Success(result.Value)); // 200 OK kèm Payload
        }

        return MapError(result);
    }

    // 3. TẶNG THÊM: Xử lý thành công cho lệnh TẠO MỚI (POST) -> 201 Created
    protected IActionResult HandleCreatedResult<T>(Result<T> result, string uri = "")
    {
        if (result.IsSuccess)
        {
            // 201 Created là con cưng của dân làm REST API chuẩn IHK
            return Created(uri, ApiResponse<T>.Success(result.Value));
        }

        return MapError(result);
    }

    // Hàm MapError y chang cái nãy mình vừa tối ưu Pattern Matching nha
    private IActionResult MapError(Result result)
    {
        if (result is IValidationResult validationResult)
        {
            return BadRequest(ApiResponse.Failure(validationResult.Errors));
        }

        var error = result.ErrorInfo; // Hoặc result.ErrorInfo tùy code ông
        var response = ApiResponse.Failure(error);

        return error switch
        {
            _ when error == AssetErrors.NotFound => NotFound(response),
            _ when error == AssetAbhaengigkeitenErrors.NotFound => NotFound(response),
            _ when error == AssetAbhaengigkeitenErrors.CircularDependency => Conflict(response),
            _ when error == AssetErrors.HasEingehendeDependencies => Conflict(response),
            _ when error == AssetErrors.AlreadyDeleted => Conflict(response),
            _ when error == AssetAbhaengigkeitenErrors.AnalysisDataUnavailable => StatusCode(
                StatusCodes.Status503ServiceUnavailable, response),
            _ when error == Error.InternalServerError => StatusCode(StatusCodes.Status500InternalServerError, response),
            _ => BadRequest(response)
        };
    }
}