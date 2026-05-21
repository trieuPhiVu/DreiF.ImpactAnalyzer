using System.Net;
using System.Text.Json;
using DreiF.AnalyzerWebClient.Services.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.KritikalitaetDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;
using DreiF.ImpactAnalyzer.Api.Application.Enums;
using DreiF.ImpactAnalyzer.Api.Application.Responses;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using DreiF.Shared.Results;

namespace DreiF.AnalyzerWebClient.Services;

public class AnalyzerApiService : IAnalyzerApiService
{
    private readonly HttpClient _httpClient;

    public AnalyzerApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Result<ImpactAnalysisReportDto>> GetImpactAnalysisAsync(Guid Id,
        AnalysisDirection direction = AnalysisDirection.Downstream,
        GraphViewStrategy strategy = GraphViewStrategy.ByBlastRadius, CancellationToken ct = default)
    {
        var url = $"/api/v1/analysis/impact/{Id}?direction={direction}&strategy={strategy}";
        try
        {
            using var responseMessage = await _httpClient.GetAsync(url, ct);
            var response = await responseMessage.Content.ReadFromJsonAsync<ApiResponse<ImpactAnalysisReportDto>>(ct);
            if (responseMessage.IsSuccessStatusCode && response?.IsSuccess == true)
            {
                return Result<ImpactAnalysisReportDto>.Success(response.Data!);
            }

            if (responseMessage.StatusCode == HttpStatusCode.BadRequest && response.Errors.Any())
            {
                return ValidationResult<ImpactAnalysisReportDto>.WithErrors(response.Errors.ToArray());
            }

            return Result<ImpactAnalysisReportDto>.Failure(response.Errors.FirstOrDefault());
        }
        catch (TaskCanceledException)
        {
            return Result<ImpactAnalysisReportDto>.Failure(Error.Timeout);
        }
        catch (HttpRequestException ex)
        {
            return Result<ImpactAnalysisReportDto>.Failure(Error.ConnectionFailed);
        }
        catch (JsonException ex)
        {
            return Result<ImpactAnalysisReportDto>.Failure(Error.InvalidResponse);
        }
    }

    public async Task<Result<List<CriticalHubDto>>> GetCriticalHubsAsync(int topN, CancellationToken ct)
    {
        var url = $"/api/v1/analysis/top-risks?topN={topN}";
        try
        {
            using var responseMessage = await _httpClient.GetAsync(url, ct);
            var response = await responseMessage.Content.ReadFromJsonAsync<ApiResponse<List<CriticalHubDto>>>(ct);
            if (responseMessage.IsSuccessStatusCode && response?.IsSuccess == true)
            {
                return Result<List<CriticalHubDto>>.Success(response.Data!);
            }
            return Result<List<CriticalHubDto>>.Failure(response.Errors.FirstOrDefault());
        }
        catch (TaskCanceledException)
        {
            return Result<List<CriticalHubDto>>.Failure(Error.Timeout);
        }
        catch (HttpRequestException ex)
        {
            return Result<List<CriticalHubDto>>.Failure(Error.ConnectionFailed);
        }
        catch (JsonException ex)
        {
            return Result<List<CriticalHubDto>>.Failure(Error.InvalidResponse);
        }
    }

    public async Task<Result<ArchitecturalAuditReportDto>> AuditArchitecturalLoopsAsync(CancellationToken ct)
    {
        var url = $"/api/v1/analysis/circular";
        try
        {
            using var responseMessage = await _httpClient.GetAsync(url, ct);
            var response = await responseMessage.Content.ReadFromJsonAsync<ApiResponse<ArchitecturalAuditReportDto>>(ct);
            if (responseMessage.IsSuccessStatusCode && response?.IsSuccess == true)
            {
                return Result<ArchitecturalAuditReportDto>.Success(response.Data!);
            }
            return Result<ArchitecturalAuditReportDto>.Failure(response.Errors.FirstOrDefault());
        }
        catch (TaskCanceledException)
        {
            return Result<ArchitecturalAuditReportDto>.Failure(Error.Timeout);
        }
        catch (HttpRequestException ex)
        {
            return Result<ArchitecturalAuditReportDto>.Failure(Error.ConnectionFailed);
        }
        catch (JsonException ex)
        {
            return Result<ArchitecturalAuditReportDto>.Failure(Error.InvalidResponse);
        }
    }
}