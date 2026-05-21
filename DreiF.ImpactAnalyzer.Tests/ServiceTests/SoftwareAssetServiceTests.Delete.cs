using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Services;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;
using DreiF.Shared.Results;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace DreiF.ImpactAnalyzer.Tests.ServiceTests;

public class SoftwareAssetServiceTests_Delete
{
    private readonly Mock<ISoftwareAssetRepository> _softwareAssetRepository;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IValidator<CreateSoftwareAssetRequest>> _createSoftwareAssetValidator;
    private readonly Mock<IValidator<UpdateSoftwareAssetRequest>> _updateSoftwareAssetValidator;
    private readonly Mock<IValidator<CreateDependencyRequest>> _createDependencyValidator;
    private readonly ISoftwareAssetService _softwareAssetService;

    public SoftwareAssetServiceTests_Delete()
    {
        _softwareAssetRepository = new Mock<ISoftwareAssetRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _createSoftwareAssetValidator = new Mock<IValidator<CreateSoftwareAssetRequest>>();
        _updateSoftwareAssetValidator = new Mock<IValidator<UpdateSoftwareAssetRequest>>();
        _createDependencyValidator = new Mock<IValidator<CreateDependencyRequest>>();
        _softwareAssetService = new SoftwareAssetService(_unitOfWork.Object, _createSoftwareAssetValidator.Object,
            _updateSoftwareAssetValidator.Object, _createDependencyValidator.Object);
    }

    // -- Eage Case -- //
    // -- id là guid rỗng -- //
    [Fact]
    public async Task DeleteAssetAsync_WithEmptyGuid_ShouldReturnFailure_InvalidId()
    {
        // -- Arrange -- //
        var emptyId = Guid.Empty;
        // -- Act -- //
        var result = await _softwareAssetService.DeleteAssetAsync(emptyId, CancellationToken.None);

        // -- Assert -- //
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetErrors.InvalidId);

        // -- Verify -- //
        _unitOfWork.Verify(u => u.SaveChangesAsync(CancellationToken.None), Times.Never);
        _softwareAssetRepository.Verify(r => r.GetByIdWithDeletedAsync(emptyId, CancellationToken.None), Times.Never);
    }

    // -- Xóa id là guid ợp lệ nhưng không tồn tại trong hệ thống -- //
    [Fact]
    public async Task DeleteAssetAsync_WhenIdNotExists_ShouldReturnFailure_NotFound()
    {
        // -- Arrange -- //
        var deleteId = Guid.NewGuid();
        _unitOfWork.Setup(u => u.SoftwareAssetRepository)
            .Returns(_softwareAssetRepository.Object);
        _softwareAssetRepository.Setup(r => r.GetByIdWithDeletedAsync(deleteId, CancellationToken.None))
            .ReturnsAsync(Result<SoftwareAsset>.Failure(AssetErrors.NotFound));

        // -- Act -- //
        var result = await _softwareAssetService.DeleteAssetAsync(deleteId, CancellationToken.None);

        // -- Assert -- //
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetErrors.NotFound);

        // -- Verify -- //
        _softwareAssetRepository.Verify(r => r.GetByIdWithDeletedAsync(deleteId, CancellationToken.None), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    [Fact]
    public async Task DeleteAssetAsync_WhenAlreadyDeleted_ShouldReturnFailure_AlreadyDeleted()
    {
        // -- Arrange -- //
        var deleteId = Guid.NewGuid();
        var asset = new SoftwareAsset("Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR");
        asset.MarkAsDeleted();
        _unitOfWork.Setup(u => u.SoftwareAssetRepository)
            .Returns(_softwareAssetRepository.Object);
        _softwareAssetRepository.Setup(r => r.GetByIdWithDeletedAsync(deleteId, CancellationToken.None))
            .ReturnsAsync(Result<SoftwareAsset>.Success(asset));

        // -- Act -- //
        var result = await _softwareAssetService.DeleteAssetAsync(deleteId, CancellationToken.None);

        // -- Assert -- //
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetErrors.AlreadyDeleted);

        // -- Verify -- //
        _softwareAssetRepository.Verify(r => r.GetByIdWithDeletedAsync(deleteId, CancellationToken.None), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    // -- có thằng đang phụ thuộc -- //
    [Fact]
    public async Task DeleteAssetAsync_WhenStillHasEingehendeDepen_ShouldReturnFailure_HasEingehendeDependencies()
    {
        // -- Arrange -- //
        var deleteId = Guid.NewGuid();
        var asset = new SoftwareAsset("Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR");
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_softwareAssetRepository.Object);
        _softwareAssetRepository.Setup(r => r.GetByIdWithDeletedAsync(deleteId, CancellationToken.None))
            .ReturnsAsync(Result<SoftwareAsset>.Success(asset));
        _softwareAssetRepository.Setup(r => r.HasEingehendeDependenciesAsync(deleteId, CancellationToken.None))
            .ReturnsAsync(Result<bool>.Failure(AssetErrors.HasEingehendeDependencies));
        // -- Act -- //
        var result = await _softwareAssetService.DeleteAssetAsync(deleteId, CancellationToken.None);

        // -- Assert -- //
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetErrors.HasEingehendeDependencies);

        // -- Verify -- //
        _softwareAssetRepository.Verify(r => r.GetByIdWithDeletedAsync(deleteId, CancellationToken.None), Times.Once);
        _softwareAssetRepository.Verify(r => r.HasEingehendeDependenciesAsync(deleteId, CancellationToken.None),
            Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    // -- Happy Case -- //
    [Fact]
    public async Task DeleteAssetAsync_WhenValidAndNoDependencies_ShouldReturnSuccess_AndSaveChanges()
    {
        var deleteId = Guid.NewGuid();
        var asset = new SoftwareAsset("Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR");
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_softwareAssetRepository.Object);
        _softwareAssetRepository.Setup(r => r.GetByIdWithDeletedAsync(deleteId, CancellationToken.None))
            .ReturnsAsync(Result<SoftwareAsset>.Success(asset));
        _softwareAssetRepository.Setup(r => r.HasEingehendeDependenciesAsync(deleteId, CancellationToken.None))
            .ReturnsAsync(Result.Success());

        // -- Act -- //
        var result = await _softwareAssetService.DeleteAssetAsync(deleteId, CancellationToken.None);

        // -- Assert -- //
        result.IsSuccess.Should().BeTrue();
        _softwareAssetRepository.Verify(r => r.GetByIdWithDeletedAsync(deleteId, CancellationToken.None), Times.Once);
        _softwareAssetRepository.Verify(r => r.HasEingehendeDependenciesAsync(deleteId, CancellationToken.None),
            Times.Once);
        _softwareAssetRepository.Verify(r => r.Delete(asset), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(CancellationToken.None), Times.Once);
    }
}