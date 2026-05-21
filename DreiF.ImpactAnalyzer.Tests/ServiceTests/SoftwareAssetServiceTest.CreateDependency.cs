using System.Runtime.InteropServices.JavaScript;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Services;
using DreiF.ImpactAnalyzer.Api.Application.Validators;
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
using ValidationResult = DreiF.ImpactAnalyzer.Api.Domain.Common.Results.ValidationResult;

namespace DreiF.ImpactAnalyzer.Tests.ServiceTests;

public class SoftwareAssetServiceTest_CreateDependency
{
    private readonly Mock<ISoftwareAssetRepository> _repoMock;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IValidator<CreateSoftwareAssetRequest>> _validator;
    private readonly Mock<IValidator<UpdateSoftwareAssetRequest>> _validatorUpdate;
    private readonly IValidator<CreateDependencyRequest> _validatorDependency;
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetServiceTest_CreateDependency()
    {
        // -- Arrange: khởi tạo các diễn viên đóng thế -- //
        _repoMock = new Mock<ISoftwareAssetRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _validator = new Mock<IValidator<CreateSoftwareAssetRequest>>();
        _validatorUpdate = new Mock<IValidator<UpdateSoftwareAssetRequest>>();
        _validatorDependency = new CreateDependencyRequestValidator();
        // -- Gắn các mock vào trong Service -- //
        _service = new SoftwareAssetService(_unitOfWork.Object,
            _validator.Object, _validatorUpdate.Object, _validatorDependency);
    }

    [Fact]
    public async Task CreateDependency_SelfReference_ShouldReturnValidationErrors()
    {
        // -- 1. Arrange --
        var sameId = Guid.NewGuid();
        var request = new CreateDependencyRequest
        {
            QuellAssetId = sameId,
            ZielAssetId = sameId, // Đố mày lọt qua được cửa Validator thật!
            Nutzungskontext = "Tự gọi chính mình",
            IstKritisch = false
        };
        // -- 2. Act --
        var result = await _service.CreateDependencyAsync(request, CancellationToken.None);

        // -- 3. Assert --
        result.IsSuccess.Should().BeFalse();
        result.Should().BeOfType<ValidationResult<DependencyEdgeDto>>();

        var validationResult = (ValidationResult<DependencyEdgeDto>)result;

        // Kiểm tra xem lỗi trả về có đúng như những gì ông viết trong CreateDependencyRequestValidator không
        validationResult.Errors.Should().Contain(e =>
            e.Code == "QuellAssetId" &&
            e.Description.Contains("Một Asset không thể tự tạo liên kết với chính nó."));

        // Đảm bảo hệ thống dừng ngay lập tức, không rớ tới SaveChanges
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateDependency_GetAllDependenciesFails_ShouldReturnAnalysisDataUnavailable()
    {
        // -- 1. Arrange --
        var request = new CreateDependencyRequest
        {
            QuellAssetId = Guid.NewGuid(),
            ZielAssetId = Guid.NewGuid(),
            Nutzungskontext = "Gọi qua API",
            IstKritisch = false
        };

        // Giả lập Repo bị tèo, trả về Failure
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable));

        // -- 2. Act --
        var result = await _service.CreateDependencyAsync(request, CancellationToken.None);

        // -- 3. Assert --
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);

        // Lỗi từ bước kéo graph rồi thì tuyệt đối không được gọi Add hay Save
        _repoMock.Verify(r => r.AddDependency(It.IsAny<AssetAbhaengigkeit>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    // =========================================================================
    // NHÓM 3: CHIẾN LƯỢC BẮT VÒNG LẶP VÔ TẬN (CIRCULAR DEPENDENCY DETECTION)
    // =========================================================================

    [Fact]
    public async Task CreateDependency_DirectCycle_ShouldReturnCircularDependencyError()
    {
        // -- Arrange (Kịch bản 3.1: B đã nối sẵn vào A. Đòi nối thêm A -> B) --
        var assetA = new SoftwareAsset("Asset A", AssetTyp.Web, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "a", "t",
            "m");
        var assetB = new SoftwareAsset("Asset B", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "b", "t",
            "m");

        // Dữ liệu chuẩn chỉnh để lọt qua vòng gửi xe của Validator thật
        var request = new CreateDependencyRequest
        {
            QuellAssetId = assetA.Id,
            ZielAssetId = assetB.Id,
            Nutzungskontext = "Giao tiếp REST", // Phải có context để lọt qua RuleFor NotEmpty
            IstKritisch = false
        };

        // Khởi tạo đồ thị hiện tại dưới DB: B -> A
        var currentGraph = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetB.Id, assetB, assetA.Id, assetA, "B gọi ngược về A", false)
        };
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(currentGraph));

        // -- Act --
        var result = await _service.CreateDependencyAsync(request, CancellationToken.None);

        // -- Assert --
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetAbhaengigkeitenErrors.CircularDependency);

        // Gác cổng thành công thì cấm tuyệt đối không cho lưu DB
        _repoMock.Verify(r => r.AddDependency(It.IsAny<AssetAbhaengigkeit>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateDependency_IndirectLongCycle_ShouldTraceDeeplyAndChoke()
    {
        // -- Arrange --
        // Khởi tạo đủ 4 Asset để Engine DFS có cái mà map, không bị Null
        var assetA = new SoftwareAsset("Asset A", AssetTyp.Web, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "a", "t",
            "m");
        var assetB = new SoftwareAsset("Asset B", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "b", "t",
            "m");
        var assetC = new SoftwareAsset("Asset C", AssetTyp.DB, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "c", "t",
            "m");
        var assetD = new SoftwareAsset("Asset D", AssetTyp.DLL, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "d", "t",
            "m");

        // Yêu cầu nối A -> B
        var request = new CreateDependencyRequest
        {
            QuellAssetId = assetA.Id,
            ZielAssetId = assetB.Id,
            Nutzungskontext = "Transitive Call",
            IstKritisch = false
        };

        // Đồ thị dưới DB đang ngầm chứa một chuỗi ẩn: B -> C -> D -> A
        var currentGraph = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetB.Id, assetB, assetC.Id, assetC, "B -> C", false),
            new AssetAbhaengigkeit(assetC.Id, assetC, assetD.Id, assetD, "C -> D", false),
            new AssetAbhaengigkeit(assetD.Id, assetD, assetA.Id, assetA, "D -> A", false) // Chí mạng là đây
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(currentGraph));

        // -- Act --
        var result = await _service.CreateDependencyAsync(request, CancellationToken.None);

        // -- Assert --
        // Phải quét ra được và chặn ngay
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetAbhaengigkeitenErrors.CircularDependency);

        _repoMock.Verify(r => r.AddDependency(It.IsAny<AssetAbhaengigkeit>()), Times.Never);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateDependency_DiamondPath_ShouldNotBeTreatedAsCycle()
    {
        // -- Arrange --
        var assetA = new SoftwareAsset("Asset A", AssetTyp.Web, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "a", "t",
            "m");
        var assetB = new SoftwareAsset("Asset B", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "b", "t",
            "m");
        var assetC = new SoftwareAsset("Asset C", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "c", "t",
            "m");
        var assetD = new SoftwareAsset("Asset D", AssetTyp.DB, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "d", "t",
            "m");

        // Yêu cầu nối A -> B
        var request = new CreateDependencyRequest
        {
            QuellAssetId = assetA.Id,
            ZielAssetId = assetB.Id,
            Nutzungskontext = "Diamond Path",
            IstKritisch = false
        };

        // DB đã có: A -> C, B -> D, C -> D. 
        // Nối thêm A -> B thì sẽ ra hình kim cương hội tụ ở D.
        var currentGraph = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetA.Id, assetA, assetC.Id, assetC, "A -> C", false),
            new AssetAbhaengigkeit(assetB.Id, assetB, assetD.Id, assetD, "B -> D", false),
            new AssetAbhaengigkeit(assetC.Id, assetC, assetD.Id, assetD, "C -> D", false)
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);

        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(currentGraph));

        // Setup GetByIdAsync để hàm chạy tới cuối cùng, mượt mà trả về DTO
        _repoMock.Setup(r => r.GetByIdAsync(assetA.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(assetA));
        _repoMock.Setup(r => r.GetByIdAsync(assetB.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(assetB));

        // -- Act --
        var result = await _service.CreateDependencyAsync(request, CancellationToken.None);

        // -- Assert --
        // Lệnh này phải THÀNH CÔNG, vì kim cương là kiến trúc hợp lệ (Ví dụ: Web gọi API1 và API2, cả 2 API cùng chọc xuống 1 DB).
        result.IsSuccess.Should().BeTrue();
        result.Value.QuellAssetName.Should().Be("Asset A");

        // Đảm bảo là đã lưu xuống DB
        _repoMock.Verify(r => r.AddDependency(It.IsAny<AssetAbhaengigkeit>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateDependency_ExistingIsolatedCycle_ShouldIgnoreAndSaveSuccessfully()
    {
        // -- Arrange --
        var assetA = new SoftwareAsset("Asset A", AssetTyp.Web, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "a", "t",
            "m");
        var assetB = new SoftwareAsset("Asset B", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "b", "t",
            "m");
        var assetX = new SoftwareAsset("Asset X", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "x", "t",
            "m");
        var assetY = new SoftwareAsset("Asset Y", AssetTyp.DB, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "y", "t",
            "m");

        var request = new CreateDependencyRequest
        {
            QuellAssetId = assetA.Id,
            ZielAssetId = assetB.Id,
            Nutzungskontext = "An toàn tuyệt đối",
            IstKritisch = false
        };

        // Đồ thị đang chứa một đống rác rưởi lặp vòng (X <-> Y) ở một góc khác
        var currentGraph = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetX.Id, assetX, assetY.Id, assetY, "X gọi Y", false),
            new AssetAbhaengigkeit(assetY.Id, assetY, assetX.Id, assetX, "Y gọi X", false)
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(currentGraph));

        _repoMock.Setup(r => r.GetByIdAsync(assetA.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(assetA));
        _repoMock.Setup(r => r.GetByIdAsync(assetB.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(assetB));

        // -- Act --
        var result = await _service.CreateDependencyAsync(request, CancellationToken.None);

        // -- Assert --
        // Hệ thống không báo lỗi nhầm, lệnh nối A -> B phải thành công
        result.IsSuccess.Should().BeTrue();
        result.Value.QuellAssetName.Should().Be("Asset A");

        _repoMock.Verify(r => r.AddDependency(It.IsAny<AssetAbhaengigkeit>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact]
    public async Task CreateDependency_IsolatedNodes_ShouldSaveAndReturnCorrectDtoWithNamesFromDb()
    {
        // -- Arrange --
        var assetA = new SoftwareAsset("Frontend App", AssetTyp.Web, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "a", "t", "m");
        var assetB = new SoftwareAsset("Payment Gateway", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Hoch, "b", "t", "m");

        var request = new CreateDependencyRequest
        {
            QuellAssetId = assetA.Id,
            ZielAssetId = assetB.Id,
            Nutzungskontext = "Thanh toán Stripe",
            IstKritisch = true
        };

        // Đồ thị rỗng hoàn toàn, 2 node chưa từng quen biết nhau
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(new List<AssetAbhaengigkeit>()));

        // Bắt buộc phải chọc xuống DB để lấy tên (Đảm bảo Datenkonsistenz)
        _repoMock.Setup(r => r.GetByIdAsync(assetA.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(assetA));
        _repoMock.Setup(r => r.GetByIdAsync(assetB.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(assetB));

        // -- Act --
        var result = await _service.CreateDependencyAsync(request, CancellationToken.None);

        // -- Assert --
        result.IsSuccess.Should().BeTrue();
        var dto = result.Value;
    
        // Tên phải được lôi ra chính xác, không được để "Unbekannt"
        dto.QuellAssetName.Should().Be("Frontend App");
        dto.ZielAssetName.Should().Be("Payment Gateway");
        dto.Nutzungskontext.Should().Be("Thanh toán Stripe");
        dto.IstKritisch.Should().BeTrue();

        // Xác nhận đã lưu
        _repoMock.Verify(r => r.AddDependency(It.IsAny<AssetAbhaengigkeit>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}