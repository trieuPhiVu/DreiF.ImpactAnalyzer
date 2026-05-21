using System.ComponentModel.DataAnnotations;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Services;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;
using DreiF.Shared.Results;
using Moq;
using FluentAssertions;
using FluentValidation;
using Microsoft.IdentityModel.Tokens;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace DreiF.ImpactAnalyzer.Tests.ServiceTests;

public class SoftwareAssetServiceTests
{
    private readonly Mock<ISoftwareAssetRepository> _repoMock;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IValidator<CreateSoftwareAssetRequest>> _validator;
    private readonly Mock<IValidator<UpdateSoftwareAssetRequest>> _validatorUpdate;
    private readonly Mock<IValidator<CreateDependencyRequest>> _validatorDependency;
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetServiceTests()
    {
        // -- Arrange: khởi tạo các diễn viên đóng thế -- //
        _repoMock = new Mock<ISoftwareAssetRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _validator = new Mock<IValidator<CreateSoftwareAssetRequest>>();
        _validatorUpdate = new Mock<IValidator<UpdateSoftwareAssetRequest>>();
        _validatorDependency = new Mock<IValidator<CreateDependencyRequest>>();
        // -- Gắn các mock vào trong Service -- //
        _service = new SoftwareAssetService(_unitOfWork.Object,
            _validator.Object, _validatorUpdate.Object,  _validatorDependency.Object);
    }

    // -- HAPPY CASE -- //
    // -- Create Asset success -- //
    [Fact]
    public async Task CreateAssetAsync_WhenRequestIsValid_ShouldReturnSuccess()
    {
        // --- Arrange --- //
        var request = new CreateSoftwareAssetRequest(
            "Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR",
            new List<Guid>());
        
        // -- Giả lập Validator: trả về trậng thái createDto hợp lệ -- //
        _validator.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        
        // -- Giả lập unit of work truy cập repo -- //
        _unitOfWork.Setup(u=>u.SoftwareAssetRepository)
            .Returns(_repoMock.Object);
        
        //  -- Giả lập SaveChanges() luôn thành công -- //
        _unitOfWork.Setup(u=>u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        
        // -- Act -- //
        var result = await _service.CreateAssetAsync(request, CancellationToken.None);
        
        // -- Assert -- //
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        
        // -- Verify những hàm có tính chất thay đổi dữ liệu -- //
        _repoMock.Verify(r=>r.Add(It.IsAny<SoftwareAsset>()), Times.Once);
        _unitOfWork.Verify(u=>u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    // -- Create Asse with dependencies list success -- //
    [Fact]
    public async Task CreateAssetAsync_WhenRequestIsValid_And_DependenciesExists_ShouldReturnSuccess()
    {
        // -- Arrange -- //
        var request = new CreateSoftwareAssetRequest(
            "Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR",
            new List<Guid>()
            {
                new Guid("fec9c6d1-75d2-40e6-a05c-db9bf6bad1cb"),
                new Guid("41745646-62f6-422b-a679-e3346c6f0458")
            });
        // -- Giả lập Validator hợp lệ -- //
        _validator.Setup(v=>v.ValidateAsync(request, It. IsAny<CancellationToken>())).ReturnsAsync(new ValidationResult());
        // -- Giả lập unit of work gọi Repo phải trả về một object thuộc Repo -- //
        _unitOfWork.Setup(u=>u.SoftwareAssetRepository).Returns(_repoMock.Object);
        // -- Giả lập _repo gọi Exists trả về true -- //
        _repoMock.Setup(r => r.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        // -- Giả lập SaveChanges() thành công -- //
        _unitOfWork.Setup(u=>u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        // -- Act -- //
        var result = await _service.CreateAssetAsync(request, CancellationToken.None);
        // -- Assert -- //
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        // -- Verify -- //
        _validator.Verify(v=>v.ValidateAsync(It.IsAny<CreateSoftwareAssetRequest>(), It.IsAny<CancellationToken>()), Times.Once);
        // -- Đảm bảo repo gọi một lần -- //
        _repoMock.Verify(r=>r.Add(It.IsAny<SoftwareAsset>()), Times.Once);
        _repoMock.Verify(r=>r.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Exactly(request.InitialDependencyIds!.Count));
        _repoMock.Verify(r=>r.AddDependencies(It.IsAny<IEnumerable<AssetAbhaengigkeit>>()), Times.Once);
        _unitOfWork.Verify(u=>u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    
    // -- EADE CASE -- //
    // -- Validation thất bại -- //
    [Fact]
    public async Task CreateAssetAsync_WhenRequestIsInvalid_ShouldReturnFailure()
    {
        // -- Arrange -- //
        var request = new CreateSoftwareAssetRequest(
            "", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "bandreif.de", 1000, "BRR",
            new List<Guid>());
        // -- Giả lập validator trả về IsValid là false
        _validator.Setup(v => v.ValidateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new List<FluentValidation.Results.ValidationFailure>
            {
                new FluentValidation.Results.ValidationFailure("Bezeichnung", "Tên Asset khng được để trống"),
                new FluentValidation.Results.ValidationFailure("VeratwortlicherEmail", "Email sai định dạng")
            }));
        // -- Act -- //
        var result = await _service.CreateAssetAsync(request, CancellationToken.None);
        // -- Assert -- //
        result.IsSuccess.Should().BeFalse();
        // -- Verify -- //
        _unitOfWork.Verify(u=>u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
    
    // -- Một trong các id phụ thuộc không tồn tại -- //
    [Fact]
    public async Task CreateAssetAsync_WhenDependencyNotExists_ShouldReturnFailure()
    {
        // -- Arrange -- //
        var request = new CreateSoftwareAssetRequest(
            "Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR",
            new List<Guid>()
            {
                new Guid("fec9c6d1-75d2-40e6-a05c-db0bf6bad1cb"),
                new Guid("41745646-62f6-422b-a679-e3346c6f0458")
            });
        _validator.Setup(v => v.ValidateAsync(It.IsAny<CreateSoftwareAssetRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _unitOfWork.Setup(u=>u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r=>r.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(false));
        // -- Act -- //
        var result = await _service.CreateAssetAsync(request, CancellationToken.None);
        // -- Assert -- //
        result.IsSuccess.Should().BeFalse();
        // -- Verify -- //
        _unitOfWork.Verify(u=>u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAssetAsync_WhenDbFailure_ShouldReturnFailure()
    {
        // -- Arange -- //
        var request = new CreateSoftwareAssetRequest(
            "Payment API", AssetTyp.API, AssetKritikalitaet.Kritisch,
            "Finance", "https://git...", "IT_Sicherheit", "ban@dreif.de", 1000, "BRR",
            new List<Guid>()
            {
                new Guid("fec9c6d1-75d2-40e6-a05c-db9bf6bad1cb"),
                new Guid("41745646-62f6-422b-a679-e3346c6f0458")
            });
        _validator.Setup(v => v.ValidateAsync(It.IsAny<CreateSoftwareAssetRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());
        _unitOfWork.Setup(u=>u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r=>r.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<bool>.Success(true));
        _unitOfWork.Setup(u=>u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("DB Connection Failed !!!"));
        // -- Act -- //
        Func<Task> act = () => _service.CreateAssetAsync(request, CancellationToken.None);
        // -- Assert -- //
        await act.Should().ThrowAsync<Exception>();
        // -- Verify -- //  
        _repoMock.Verify(r=>r.Add(It.IsAny<SoftwareAsset>()), Times.Once);
        _repoMock.Verify(r=>r.AddDependencies(It.IsAny<IEnumerable<AssetAbhaengigkeit>>()), Times.Once);
        _unitOfWork.Verify(u=>u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}