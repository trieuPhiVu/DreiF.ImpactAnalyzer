using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Services;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;
using DreiF.Shared.Results;
using FluentAssertions;
using FluentValidation;
using Moq;

namespace DreiF.ImpactAnalyzer.Tests.ServiceTests;

public class SoftwareAssetServiuceTests_AuditArchitecturalLoopsAsync
{
    private readonly Mock<ISoftwareAssetRepository> _repoMock;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IValidator<CreateSoftwareAssetRequest>> _validator;
    private readonly Mock<IValidator<UpdateSoftwareAssetRequest>> _validatorUpdate;
    private readonly Mock<IValidator<CreateDependencyRequest>> _validatorDependency;
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetServiuceTests_AuditArchitecturalLoopsAsync()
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
    #region 1. KỊCH BẢN THẤT BẠI
    
    [Fact]
    public async Task AuditArchitecturalLoopsAsync_WhenDataUnavailable_ShouldReturnFailure()
    {
        // Arrange
        _unitOfWork.Setup(u=>u.SoftwareAssetRepository)
            .Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(new List<AssetAbhaengigkeit>()));

        // Act
        var result = await _service.AuditArchitecturalLoopsAsync(CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
    }

    #endregion

    #region 2. KỊCH BẢN KHÔNG CÓ VÒNG LẶP (CLEAN ARCHITECTURE)

    [Fact]
    public async Task AuditArchitecturalLoopsAsync_WithDiamondGraph_ShouldFindZeroCycles()
    {
        // Arrange: A -> B -> D và A -> C -> D (Diamond, không có lặp ngược)
        var a = new SoftwareAsset("A", AssetTyp.Web, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");
        var b = new SoftwareAsset("B", AssetTyp.API, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");
        var c = new SoftwareAsset("C", AssetTyp.API, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");
        var d = new SoftwareAsset("D", AssetTyp.DB, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");

        var assets = new List<SoftwareAsset> { a, b, c, d };
        var deps = new List<AssetAbhaengigkeit>
        {
            new(a.Id, a, b.Id, b, "A calls B", false),
            new(a.Id, a, c.Id, c, "A calls C", false),
            new(b.Id, b, d.Id, d, "B calls D", false),
            new(c.Id, c, d.Id, d, "C calls D", false)
        };

        _unitOfWork.Setup(u=>u.SoftwareAssetRepository)
            .Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(assets));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(deps));

        // Act
        var result = await _service.AuditArchitecturalLoopsAsync(CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalNodesScanned.Should().Be(4);
        result.Value.TotalCyclesFound.Should().Be(0); // Đảm bảo Diamond không bị nhận nhầm là Cycle
        result.Value.DetectedCycles.Should().BeEmpty();
    }

    #endregion

    #region 3. KỊCH BẢN PHÁT HIỆN VÒNG LẶP & KHỬ TRÙNG

    [Fact]
    public async Task AuditArchitecturalLoopsAsync_WithSimpleCycle_ShouldDetectAndCalculateCorrectly()
    {
        // Arrange: A -> B -> A
        var a = new SoftwareAsset("Service A", AssetTyp.Web, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");
        var b = new SoftwareAsset("Service B", AssetTyp.API, AssetKritikalitaet.Kritisch, "", "", "", "", 0, "");

        var assets = new List<SoftwareAsset> { a, b };
        var deps = new List<AssetAbhaengigkeit>
        {
            new(a.Id, a, b.Id, b, "A needs B", false),
            new(b.Id, b, a.Id, a, "B calls back A", true) 
        };
        _unitOfWork.Setup(u=>u.SoftwareAssetRepository)
            .Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(assets));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(deps));

        // Act
        var result = await _service.AuditArchitecturalLoopsAsync(CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCyclesFound.Should().Be(1);
        
        var cycle = result.Value.DetectedCycles.First();
        
        // Kiểm tra Kritikalitaet lớn nhất được lấy ra (B là Kritisch, A là Mittel -> Chọn Kritisch)
        cycle.HighestKritikalitaet.Should().Be("Kritisch");
        
        // Kiểm tra chuỗi Path có chứa đủ tên các Node không
        cycle.CyclePath.Should().Contain("Service A");
        cycle.CyclePath.Should().Contain("Service B");
        
        // Kiểm tra chi tiết Edges (kante)
        cycle.Edges.Should().HaveCount(2);
        cycle.Edges.Should().Contain(e => e.QuellAssetId == a.Id && e.ZielAssetId == b.Id);
        cycle.Edges.Should().Contain(e => e.QuellAssetId == b.Id && e.ZielAssetId == a.Id);
    }

    [Fact]
    public async Task AuditArchitecturalLoopsAsync_WithThreeNodeCycle_ShouldNormalizeAndAvoidDuplicates()
    {
        // Arrange: A -> B -> C -> A
        var a = new SoftwareAsset("A", AssetTyp.Web, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");
        var b = new SoftwareAsset("B", AssetTyp.API, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");
        var c = new SoftwareAsset("C", AssetTyp.API, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");

        var assets = new List<SoftwareAsset> { a, b, c };
        var deps = new List<AssetAbhaengigkeit>
        {
            new(a.Id, a, b.Id, b, "A->B", false),
            new(b.Id, b, c.Id, c, "B->C", false),
            new(c.Id, c, a.Id, a, "C->A", false)
        };
        _unitOfWork.Setup(u=>u.SoftwareAssetRepository)
            .Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(assets));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(deps));

        // Act
        var result = await _service.AuditArchitecturalLoopsAsync(CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        
        // Cực kỳ quan trọng: Dù đi qua 3 node, nó chỉ được phép tính là MỘT vòng lặp duy nhất nhờ cơ chế Hash Normalize
        result.Value.TotalCyclesFound.Should().Be(1);
        result.Value.DetectedCycles.First().Edges.Should().HaveCount(3);
    }

    [Fact]
    public async Task AuditArchitecturalLoopsAsync_WithDisconnectedSubgraphs_ShouldFindMultipleCycles()
    {
        // Arrange: 
        // Cụm 1: A -> B -> A
        // Cụm 2: C -> D -> C (Hai cụm này không liên quan gì nhau)
        var a = new SoftwareAsset("A", AssetTyp.API, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");
        var b = new SoftwareAsset("B", AssetTyp.API, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");
        var c = new SoftwareAsset("C", AssetTyp.Web, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");
        var d = new SoftwareAsset("D", AssetTyp.API, AssetKritikalitaet.Mittel, "", "", "", "", 0, "");

        var assets = new List<SoftwareAsset> { a, b, c, d };
        var deps = new List<AssetAbhaengigkeit>
        {
            // Cycle 1
            new(a.Id, a, b.Id, b, "A->B", false),
            new(b.Id, b, a.Id, a, "B->A", false),
            // Cycle 2
            new(c.Id, c, d.Id, d, "C->D", false),
            new(d.Id, d, c.Id, c, "D->C", false)
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(assets));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(deps));

        // Act
        var result = await _service.AuditArchitecturalLoopsAsync(CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalNodesScanned.Should().Be(4);
        result.Value.TotalCyclesFound.Should().Be(2); // Phải phát hiện đủ cả 2 vòng lặp ở 2 cụm
    }
    [Fact]
    public async Task AuditArchitecturalLoopsAsync_WithSelfLoop_ShouldDetectProperly()
    {
        // Arrange: Asset tự trỏ vào chính nó (A -> A)
        var a = new SoftwareAsset("A (Self Loop)", AssetTyp.API, AssetKritikalitaet.Hoch, "", "", "", "", 0, "");
    
        var assets = new List<SoftwareAsset> { a };
        var deps = new List<AssetAbhaengigkeit>
        {
            new(a.Id, a, a.Id, a, "A depends on A", false)
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(assets));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>())).ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(deps));

        // Act
        var result = await _service.AuditArchitecturalLoopsAsync(CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalCyclesFound.Should().Be(1);
    
        var cycle = result.Value.DetectedCycles.First();
        cycle.Edges.Should().HaveCount(1); // Vòng lặp chỉ có 1 cạnh duy nhất
        cycle.HighestKritikalitaet.Should().Be("Hoch");
    }
    [Fact]
    public async Task AuditArchitecturalLoopsAsync_WithEmptyGraph_ShouldReturnSuccessWithZeroCycles()
    {
        // Arrange
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(new List<SoftwareAsset>()));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(new List<AssetAbhaengigkeit>()));

        // Act
        var result = await _service.AuditArchitecturalLoopsAsync(CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalNodesScanned.Should().Be(0);
        result.Value.TotalCyclesFound.Should().Be(0);
        result.Value.DetectedCycles.Should().BeEmpty();
    }
    #endregion
}