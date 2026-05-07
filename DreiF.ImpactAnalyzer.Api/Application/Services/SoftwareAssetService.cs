using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;
using FluentValidation;

namespace DreiF.ImpactAnalyzer.Api.Application.Services;

public class SoftwareAssetService : ISoftwareAssetService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateSoftwareAssetRequest> _softwareAssetValidator;

    public SoftwareAssetService(IUnitOfWork unitOfWork, IValidator<CreateSoftwareAssetRequest> softwareAssetValidator)
    {
        _unitOfWork = unitOfWork;
        _softwareAssetValidator = softwareAssetValidator;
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

    public async Task<Result<Guid>> CreateAssetAsync(CreateSoftwareAssetRequest request, CancellationToken cancellationToken)
    {
        // -- Kêu validator ra xét dto -- //
        var resultValidator = await _softwareAssetValidator.ValidateAsync(request, cancellationToken);
        if (!resultValidator.IsValid)
        {
            var errorMessages = string.Join(" - ",resultValidator.Errors.Select(e => e.ErrorMessage).ToList());
            return Result<Guid>.Failure(errorMessages, Error.ValidationFailed);
        }
        // -- kiểm tra xem id dependencies có tồn tại trong hệ thống không -- //
        if (request.InitialDependencyIds != null && request.InitialDependencyIds.Any())
        {
            foreach (var dependency in request.InitialDependencyIds)
            {
                var existsResult = await _unitOfWork.SoftwareAssetRepository.ExistsAsync(dependency, cancellationToken);
                if (!existsResult.Value)
                {
                    return Result<Guid>.Failure($"Asset phụ thuộc với ID {dependency} không tồn tại", Error.NotFound);
                }
            }
        }
        // -- khởi tạo asset trên ram -- //
        var newAsset = new SoftwareAsset(
            request.Bezeichnung,
            request.Typ,
            request.Kritikalitaet,
            request.SystemGruppe,
            request.TechnischerPfad,
            request.Verantwortlicher,
            request.VerantwortlicherEmail,
            request.BetroffeneNutzerZahl,
            request.Kundensegment
        );
        _unitOfWork.SoftwareAssetRepository.Add(newAsset);
        // -- thiết lập quan hệ giữa asset - dependencies -- //
        if (request.InitialDependencyIds != null && request.InitialDependencyIds.Any())
        {
            var assetAbhaengigkeiten = request.InitialDependencyIds.Select(id => new AssetAbhaengigkeit(
                newAsset.Id,
                id,
                "Khởi tạo liên kết Asset moi",
                false));
            _unitOfWork.SoftwareAssetRepository.AddDependencies(assetAbhaengigkeiten);
        }
        // -- thực thi  -- //
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        // -- trả về id asset mới -- //
        return Result<Guid>.Success(newAsset.Id);
    }
}