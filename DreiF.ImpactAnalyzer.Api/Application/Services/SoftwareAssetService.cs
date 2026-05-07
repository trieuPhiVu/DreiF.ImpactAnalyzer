using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;

namespace DreiF.ImpactAnalyzer.Api.Application.Services;

public class SoftwareAssetService : ISoftwareAssetService
{
    private readonly IUnitOfWork _unitOfWork;

    public SoftwareAssetService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<SoftwareAssetDetailDto>> GetAssetDetailsByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return Result<SoftwareAssetDetailDto>.Failure(Error.InvalidId);
        }

        var asset = await _unitOfWork.SoftwareAssetRepository.GetWithDetailsAsync(id);
        if (!asset.IsSuccess)
        {
            return Result<SoftwareAssetDetailDto>.Failure(asset.ErrorInfo);
        }

        var assetResponse = new SoftwareAssetDetailDto()
        {
            Id = asset.Value!.Id,
            Bezeichnung = asset.Value.Bezeichnung,
            Typ = asset.Value.Typ.ToString(),
            Status = asset.Value.Status.ToString(),
            Kritikalitaet = asset.Value.Kritikalitaet.ToString(),
            BetroffeneNutzerZahl = asset.Value.BetroffeneNutzerZahl,
            SystemGruppe = asset.Value.SystemGruppe,
            Verantwortlicher = asset.Value.Verantwortlicher,
            VerantwortlicherEmail = asset.Value.VerantwortlicherEmail,
            TechnischerPfad = asset.Value.TechnischerPfad,
            LastAuditDate = asset.Value.LastAuditDate,
            Dependencies = asset.Value.AusgehendeAbhaengigkeiten.Select(a => new DependencyDto()
            {
                ZielAssetId = a.ZielAssetId,
                ZielAssetName = a.ZielAsset.Bezeichnung,
                Nutzungskontext = a.Nutzungskontext,
                IstKritisch = a.IstKritisch
            }).ToList()
        };
        return Result<SoftwareAssetDetailDto>.Success(assetResponse);
    }

    public async Task<Result<List<SoftwareAssetResponseDto>>> GetAllAssetsAsync()
    {
        var assets = await _unitOfWork.SoftwareAssetRepository.GetAllAsync();
        var assetResponses = assets.Value!.Select(a => new SoftwareAssetResponseDto()
        {
            Id = a.Id,
            Bezeichnung = a.Bezeichnung,
            Typ = a.Typ.ToString(),
            Status = a.Status.ToString(),
            Kritikalitaet = a.Kritikalitaet.ToString(),
            BetroffeneNutzerZahl = a.BetroffeneNutzerZahl,
        }).ToList();
        return Result<List<SoftwareAssetResponseDto>>.Success(assetResponses);
    }
}