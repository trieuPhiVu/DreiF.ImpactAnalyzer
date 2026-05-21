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

public class SoftwareAssetServiceTests_Update
{
    private readonly Mock<ISoftwareAssetRepository> _repoMock;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IValidator<CreateSoftwareAssetRequest>> _validator;
    private readonly Mock<IValidator<UpdateSoftwareAssetRequest>> _validatorUpdate;
    private readonly Mock<IValidator<CreateDependencyRequest>> _validatorDependency;
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetServiceTests_Update()
    {
        // -- Arrange: khởi tạo các diễn viên đóng thế -- //
        _repoMock = new Mock<ISoftwareAssetRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _validator = new Mock<IValidator<CreateSoftwareAssetRequest>>();
        _validatorUpdate = new Mock<IValidator<UpdateSoftwareAssetRequest>>();
        _validatorDependency = new Mock<IValidator<CreateDependencyRequest>>();
        // -- Gắn các mock vào trong Service -- //
        _service = new SoftwareAssetService(_unitOfWork.Object,
            _validator.Object, _validatorUpdate.Object, _validatorDependency.Object);
    }

    // -- Happy case: Cập nhật mọi thứ metadata và delta dependencies -- //
    [Fact]
    public async Task UpdateAssetAsync_WithDeltaDependencies_ShouldUpdateMetadataAndOnlyDeltaDependencies()
    {
        // -- Arrange -- //
        // -- chuẩn bị id cần update và 3 trạng thái phụ thuộc -- //
        var assetId = Guid.NewGuid();
        var idToRemove = Guid.NewGuid();
        var idToAdd = Guid.NewGuid();
        var idToKeep = Guid.NewGuid();

        // -- Giả lập asset trong db có assetId và chứa 2 phụ thuộc ngoài idToKeep và idToRemove -- //
        var existingAsset = new SoftwareAsset("Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR");

        // -- Giả lập có properties để chứa danh sách dependency hiện tại -- //
        var existingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetId, idToKeep, "Old context", false),
            new AssetAbhaengigkeit(assetId, idToRemove, "Old context", false)
        };
        existingAsset.SetAusgehendeAbhaengigkeiten(existingDependencies);
        // -- Giả lập request gửi lên -- //
        var updateRequest = new UpdateSoftwareAssetRequest(assetId, "Payment API Update", AssetTyp.API,
            AssetStatus.Aktiv,
            AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "tobias@dreif.de", 2000, "BRR", "Update Asset",
            new List<Guid>() { idToKeep, idToAdd });

        // -- Giả lập validator và repo trong service -- //
        _validatorUpdate.Setup(v => v.ValidateAsync(updateRequest, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetByIdWithDependenciesAsync(assetId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(existingAsset));
        _repoMock.Setup(r => r.ExistsAsync(idToAdd, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));

        // -- Act -- //
        var result = await _service.UpdateAssetAsync(updateRequest, CancellationToken.None);

        // -- Assert -- //
        // -- Đảm bảo thành cong -- //
        Assert.True(result.IsSuccess);

        // -- Đảm bảo Bezeichnung, email, betroffeneNutzer đã được thay đổi -- //
        Assert.Equal("Payment API Update", existingAsset.Bezeichnung);
        Assert.Equal("tobias@dreif.de", existingAsset.VerantwortlicherEmail);
        Assert.Equal(2000, existingAsset.BetroffeneNutzerZahl);

        // -- Verify -- //
        // -- Đảm bảo logic xóa phụ thuộc ựược gọi vs đúng id remove -- //
        _repoMock.Verify(
            r => r.RemoveDependencies(It.Is<List<AssetAbhaengigkeit>>(list =>
                list.Count == 1 && list.First().ZielAssetId == idToRemove)), Times.Once);
        // -- Đảm bảo logic xóa phụ thuộc ựược gọi vs đúng id add -- //
        _repoMock.Verify(
            r => r.AddDependencies(It.Is<List<AssetAbhaengigkeit>>(list =>
                list.Count == 1 && list.First().ZielAssetId == idToAdd)), Times.Once);
        // -- Đảm bảo SaveChanges đã thực thi -- //
        _unitOfWork.Verify(
            u => u.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task UpdateAssetAsync_WithoutDeltaDependencies_ShouldUpdateMetadata()
    {
        // -- Arrange -- //
        // -- chuẩn bị id cần update và 1 trạng thái phụ thuộc -- //
        var assetId = Guid.NewGuid();
        var idToKeep = Guid.NewGuid();

        // -- Giả lập asset trong db có assetId và chứa 1 phụ thuộc ngoai -- //
        var existingAsset = new SoftwareAsset("Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR");

        // -- Giả lập có properties để chứa danh sách dependency hiện tại -- //
        var existingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetId, idToKeep, "aktuell context", false),
        };
        existingAsset.SetAusgehendeAbhaengigkeiten(existingDependencies);
        // -- Giả lập request gửi lên -- //
        var updateRequest = new UpdateSoftwareAssetRequest(assetId, "Payment API Update", AssetTyp.API,
            AssetStatus.Aktiv,
            AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "tobias@dreif.de", 2000, "BRR", "Update Asset",
            new List<Guid>() { idToKeep });

        // -- Giả lập validator và repo trong service -- //
        _validatorUpdate.Setup(v => v.ValidateAsync(updateRequest, CancellationToken.None))
            .ReturnsAsync(new ValidationResult());
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetByIdWithDependenciesAsync(assetId, CancellationToken.None))
            .ReturnsAsync(Result<SoftwareAsset>.Success(existingAsset));

        // -- Act -- //
        var result = await _service.UpdateAssetAsync(updateRequest, CancellationToken.None);
        // -- Assert -- //
        // -- Đảm bảo thành cong -- //
        Assert.True(result.IsSuccess);

        // -- Đảm bảo Bezeichnung, email, betroffeneNutzer đã được thay đổi -- //
        Assert.Equal("Payment API Update", existingAsset.Bezeichnung);
        Assert.Equal("tobias@dreif.de", existingAsset.VerantwortlicherEmail);
        Assert.Equal(2000, existingAsset.BetroffeneNutzerZahl);

        // -- Verify -- //
        // -- Đảm bảo logic xóa phụ thuộc ựược gọi vs đúng id remove -- //
        _repoMock.Verify(
            r => r.RemoveDependencies(It.IsAny<List<AssetAbhaengigkeit>>()), Times.Never);
        // -- Đảm bảo logic xóa phụ thuộc ựược gọi vs đúng id add -- //
        _repoMock.Verify(
            r => r.AddDependencies(It.IsAny<List<AssetAbhaengigkeit>>()), Times.Never);
        // -- Đảm bảo SaveChanges đã thực thi -- //
        _unitOfWork.Verify(
            u => u.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task UpdateAssetAsync_WhenRequestIsInvalid_ShouldReturnFailedValidationResult()
    {
        // -- Arrange -- //
        // -- chuẩn bị id cần update -- //
        var assetId = Guid.NewGuid();

        // -- Giả lập asset trong db có assetId và chứa 2 phụ thuộc ngoài idToKeep và idToRemove -- //
        var existingAsset = new SoftwareAsset("Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR");

        // -- Giả lập request gửi lên -- //
        var updateRequest = new UpdateSoftwareAssetRequest(assetId, "", AssetTyp.API,
            AssetStatus.InAktiv,
            AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "tobiasdreif.de", 2000, "BRR", "",
            new List<Guid>());

        // -- Giả lập validator trong service -- //
        _validatorUpdate.Setup(v => v.ValidateAsync(updateRequest, CancellationToken.None))
            .ReturnsAsync(new ValidationResult(new List<FluentValidation.Results.ValidationFailure>
            {
                new FluentValidation.Results.ValidationFailure("Bezeichnung", "Tên Asset không được để trống"),
                new FluentValidation.Results.ValidationFailure("VeratwortlicherEmail", "Email sai định dạng"),
                new ValidationFailure("ChangeReason", "Không thể thay đổi trạng thái hoặc kritikalitat mà không có lý do")
            }));
        
        // -- Act -- //
        var result = await _service.UpdateAssetAsync(updateRequest, CancellationToken.None);
        // -- Assert -- //
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(Error.ValidationFailed);
        _unitOfWork.Verify(v=>v.SoftwareAssetRepository, Times.Never);
        _unitOfWork.Verify(v=>v.SaveChangesAsync(CancellationToken.None), Times.Never);
    }
    [Fact]
    public async Task UpdateAssetAsync_WhenAssetNotExists_ShouldReturnNotFoundFailure()
    {
        // -- Arrange -- //
        // -- chuẩn bị id cần update -- //
        var assetId = Guid.NewGuid();
        
        // -- Giả lập request gửi lên -- //
        var updateRequest = new UpdateSoftwareAssetRequest(assetId, "Payment API Update", AssetTyp.API,
            AssetStatus.Aktiv,
            AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "tobias@dreif.de", 2000, "BRR", "Update Asset",
            new List<Guid>());
        
        // -- Giả lập validatior -- //
        _validatorUpdate.Setup(v=>v.ValidateAsync(updateRequest, CancellationToken.None))
            .ReturnsAsync(new ValidationResult());
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetByIdWithDependenciesAsync(assetId, CancellationToken.None))
            .ReturnsAsync(Result<SoftwareAsset>.Failure(AssetErrors.NotFound));
        
        // -- Act -- //
        var result = await _service.UpdateAssetAsync(updateRequest, CancellationToken.None);
        
        // -- Assert -- //
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetErrors.NotFound);
        _repoMock.Verify(v => v.GetByIdWithDependenciesAsync(assetId, CancellationToken.None), Times.Once);
        _unitOfWork.Verify(v => v.SaveChangesAsync(CancellationToken.None), Times.Never);
    }

    [Fact]
    public async Task UpdateAssetAsync_WhenDependencyNotExists_ShouldReturnAssetDependencyNotExistsFailure()
    {
        // -- Arrange -- //
        // -- chuẩn bị id cần update -- //
        var assetId = Guid.NewGuid();
        var idToAdd = Guid.NewGuid();
        var idToKeep = Guid.NewGuid();
        var existingAsset = new SoftwareAsset("Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR");

        // -- Giả lập có properties để chứa danh sách dependency hiện tại -- //
        var existingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetId, idToKeep, "aktuell context", false),
        };
        existingAsset.SetAusgehendeAbhaengigkeiten(existingDependencies);
        // -- Giả lập request gửi lên -- //
        var updateRequest = new UpdateSoftwareAssetRequest(assetId, "Payment API Update", AssetTyp.API,
            AssetStatus.Aktiv,
            AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "tobias@dreif.de", 2000, "BRR", "Update Asset",
            new List<Guid>() { idToKeep, idToAdd });
        
        // -- Giả lập validator và repo -- // 
        _validatorUpdate.Setup(v => v.ValidateAsync(updateRequest, CancellationToken.None))
            .ReturnsAsync(new ValidationResult());
        _unitOfWork.Setup(u=>u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r=>r.GetByIdWithDependenciesAsync(updateRequest.Id, CancellationToken.None))
            .ReturnsAsync(Result<SoftwareAsset>.Success(existingAsset));
        _repoMock.Setup(r=>r.ExistsAsync(idToAdd, CancellationToken.None))
            .ReturnsAsync(Result<bool>.Success(false));
        
        // -- Act -- //
        var result = await _service.UpdateAssetAsync(updateRequest, CancellationToken.None);
        
        // -- Assert -- //
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetErrors.NotFound);
        _validatorUpdate.Verify(v => v.ValidateAsync(updateRequest, CancellationToken.None), Times.Once);
        _repoMock.Verify(r=>r.GetByIdWithDependenciesAsync(updateRequest.Id ,CancellationToken.None), Times.Once);
        _repoMock.Verify(r=>r.ExistsAsync(idToAdd, CancellationToken.None), Times.Once);
        _repoMock.Verify(r=>r.RemoveDependencies(It.IsAny<IEnumerable<AssetAbhaengigkeit>>()), Times.Never);
        _repoMock.Verify(r=>r.AddDependencies(It.IsAny<IEnumerable<AssetAbhaengigkeit>>()), Times.Never);
        _unitOfWork.Verify(v => v.SaveChangesAsync(CancellationToken.None), Times.Never);
    }
}