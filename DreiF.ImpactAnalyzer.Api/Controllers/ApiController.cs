using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Responses;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using Microsoft.AspNetCore.Components.Forms.Mapping;
using Microsoft.AspNetCore.Mvc;

namespace DreiF.ImpactAnalyzer.Api.Controllers;
[ApiController]
public abstract class ApiController : ControllerBase
{
    protected IActionResult HandleResult(Result result)
    {
        if (result.IsSuccess)
        {
            // Trả về cái vỏ thành công chuẩn, không chứa data (thường là 200 OK)
            return Ok(ApiResponse.Success()); 
        }

        // Nếu thất bại, để MapError lo việc dán tem HTTP Status Code
        return MapError(result);
    }
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            if (result.Value != null) return Ok(ApiResponse<T>.Success(result.Value));
        }
        return MapError(result);
    }

    private IActionResult MapError(Result result)
    {
        // 1. Nếu Result co implement IValidationResult (Chứa danh sách lỗi)
        // Đây là chỗ hứng trọn cái mảng lỗi của FluentValidation
        if (result is IValidationResult validationResult)
        {
            return BadRequest(ApiResponse.Failure(validationResult.Errors)); // 400
        }

        // 2. Nếu là lỗi đơn lẻ thông thường
        var error = result.ErrorInfo;
        var response = ApiResponse.Failure(error);

        return error.Code switch
        {
            // 404: Không tìm thấy tài nguyên
            "Asset.NotFound" => NotFound(response),

            // 409: Xung đột dữ liệu (Rất chuẩn cho lỗi Circular Dependency)
            "Asset.CircularDependency" => Conflict(response),

            // 400: Lỗi cú pháp hoặc ID tào lao
            "Error.InvalidId" => BadRequest(response),

            // 500: Lỗi Server (Cái này ông nên log lại ở Middleware)
            "General.InternalServer" => StatusCode(500, response),

            // Mặc định: Nếu không khớp cái nào thì cứ 400 cho an toàn
            _ => BadRequest(response)
        };
    }
}