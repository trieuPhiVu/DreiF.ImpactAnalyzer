using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Services;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Results;
using DreiF.ImpactAnalyzer.Api.Domain.Entities;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using DreiF.ImpactAnalyzer.Api.Domain.Interfaces;
using FluentAssertions;
using FluentValidation;
using Moq;

namespace DreiF.ImpactAnalyzer.Tests.ServiceTests;

public class SoftwareAssetServiceTests_ImpactAnalyzer_Downstream
{
    private readonly Mock<ISoftwareAssetRepository> _repoMock;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IValidator<CreateSoftwareAssetRequest>> _validator;
    private readonly Mock<IValidator<UpdateSoftwareAssetRequest>> _validatorUpdate;
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetServiceTests_ImpactAnalyzer_Downstream()
    {
        // -- Arrange: khởi tạo các diễn viên đóng thế -- //
        _repoMock = new Mock<ISoftwareAssetRepository>();
        _unitOfWork = new Mock<IUnitOfWork>();
        _validator = new Mock<IValidator<CreateSoftwareAssetRequest>>();
        _validatorUpdate = new Mock<IValidator<UpdateSoftwareAssetRequest>>();

        // -- Gắn các mock vào trong Service -- //
        _service = new SoftwareAssetService(_unitOfWork.Object,
            _validator.Object, _validatorUpdate.Object);
    }

    // -- Happy Path -- //
    // -- Trường hợp đường thẳng A -> B -> C. Không cớ ai gọi lại ai
    [Fact]
    public async Task AnalyzerImpact_LinearWithoutCircularDependency_ShouldLoopAndReturnCorrectAssets()
    {
        // -- Arrange -- //
        var dmsAsset = new SoftwareAsset(
            "Dokumentenspeicher (DMS)", AssetTyp.DB, AssetStatus.Aktiv, AssetKritikalitaet.Kritisch,
            "dms.intern.local", "Storage Team", "storage@dreif.de"
        );

        var vorlageAsset = new SoftwareAsset(
            "Vorlageverwaltung", AssetTyp.DLL, AssetStatus.Aktiv, AssetKritikalitaet.Hoch,
            "vorlage.intern.local", "Office Team", "office@dreif.de"
        );

        var eAkteKernAsset = new SoftwareAsset(
            "E-Akte Kernsystem", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Kritisch,
            "kern.eakte.local", "Core Team", "core@dreif.de"
        );
        var dmsId = dmsAsset.Id;
        var vorlageId = vorlageAsset.Id;
        var eAkteKernId = eAkteKernAsset.Id;

        // Gom tụi nó vô Mock DB
        var mockExistingAssets = new List<SoftwareAsset> { dmsAsset, vorlageAsset, eAkteKernAsset };

        // 3. Setup Dependencies (Mô phỏng: Kern và Vorlage đều xài chung DMS)
        // Tùy cách ông viết Constructor cho AssetAbhaengigkeit, tui xài Object Initializer cho Quell/Ziel
        var mockExistingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(eAkteKernId, eAkteKernAsset, dmsId, dmsAsset, "Kern lưu hồ sơ xuống DMS", false),
            new AssetAbhaengigkeit(vorlageId, vorlageAsset, dmsId, dmsAsset, "Vorlage lưu template xuống DMS", false)
        };
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockExistingDependencies));

        // -- Act -- //
        var service = await _service.ImpactAnalysisAsync(eAkteKernId, AnalysisDirection.Downstream, CancellationToken.None);

        // -- Assert -- //
        service.IsSuccess.Should().BeTrue();
        service.Value.HasCircularDependency.Should().BeFalse();
        service.Value.TotalAffectedNodes.Should().Be(1);
    }

    [Fact]
    public async Task AnalyzerImnpact_WithCircularDependency_ShouldBreakLoopAndReturnCorrectAssets()
    {
        var assetA = Guid.NewGuid();
        var assetB = Guid.NewGuid();
        var assetC = Guid.NewGuid();
        var mockDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetA, assetB, "A cần B để hoạt động", false),
            new AssetAbhaengigkeit(assetB, assetC, "B cần C để hoạt động", false),
            new AssetAbhaengigkeit(assetC, assetA, "B cần C để hoạt động", false)
        };
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockDependencies));

        // -- Act -- //
        var service = await _service.ImpactAnalysisAsync(assetA, AnalysisDirection.Downstream, CancellationToken.None);

        // -- Assert -- //
        // -- Assert -- //
        service.IsSuccess.Should().BeTrue();
        service.Value.HasCircularDependency.Should().BeTrue();
        service.Value.TotalAffectedNodes.Should().Be(2);
    }

    [Fact]
    public async Task AnalyzerImpact_HaveBranchWithoutCircularDependencies_ShouldReturnAllBranchAssets()
    {
        var assetA = Guid.NewGuid();
        var assetB = Guid.NewGuid();
        var assetC = Guid.NewGuid();
        var assetD = Guid.NewGuid();
        var mockDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetA, assetB, "A cần B để hoạt động", false),
            new AssetAbhaengigkeit(assetB, assetC, "B cần C để hoạt động", false),
            new AssetAbhaengigkeit(assetB, assetD, "B cần D để hoạt động", false),
            new AssetAbhaengigkeit(assetC, assetD, "C cần D để hoạt động", false)
        };
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockDependencies));

        // -- Act -- //
        var service = await _service.ImpactAnalysisAsync(assetA, AnalysisDirection.Downstream, CancellationToken.None);

        // -- Assert -- //
        // -- Assert -- //
        service.IsSuccess.Should().BeTrue();
        service.Value.HasCircularDependency.Should().BeFalse();
        service.Value.TotalAffectedNodes.Should().Be(3);
    }

    [Fact]
    public async Task AnalyzerImpact_DiamondPath_ShouldNotDuplicateNodes()
    {
        // -- Arrange -- 
        var assetA = Guid.NewGuid();
        var assetB = Guid.NewGuid();
        var assetC = Guid.NewGuid();
        var assetD = Guid.NewGuid(); // Nốt D bị cả B và C gọi

        var mockDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetA, assetB, "A -> B", false),
            new AssetAbhaengigkeit(assetA, assetC, "A -> C", false),
            new AssetAbhaengigkeit(assetB, assetD, "B -> D", false),
            new AssetAbhaengigkeit(assetC, assetD, "C -> D", false)
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockDependencies));

        // -- Act --
        var result = await _service.ImpactAnalysisAsync(assetA, AnalysisDirection.Downstream, CancellationToken.None);

        // -- Assert --
        result.IsSuccess.Should().BeTrue();
        result.Value.TotalAffectedNodes.Should().Be(3); // B, C, D

        // BẮT LỖI Ở ĐÂY: Chắc chắn thằng D chỉ xuất hiện 1 lần duy nhất trong list Nodes
        var countOfD = result.Value.Nodes.Count(n => n.AssetId == assetD);
        countOfD.Should().Be(1, "Bởi vì thằng D bị trùng đường đi, nhưng kết quả không được đếm đúp!");
    }

    [Fact]
    public async Task AnalyzerImpact_SelfLoopDependency_ShouldHandleGracefully()
    {
        // -- Arrange -- 
        var assetA = Guid.NewGuid();
        var assetB = Guid.NewGuid();

        var mockDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(assetA, assetA, "A tự gọi A (Dữ liệu rác)", false),
            new AssetAbhaengigkeit(assetA, assetB, "A -> B", false)
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockDependencies));

        // -- Act --
        var result = await _service.ImpactAnalysisAsync(assetA, AnalysisDirection.Downstream, CancellationToken.None);

        // -- Assert --
        result.IsSuccess.Should().BeTrue();
        result.Value.HasCircularDependency.Should().BeTrue(); // Báo cờ vòng lặp
        result.Value.TotalAffectedNodes.Should().Be(1); // Chỉ lấy thằng B, bỏ qua thằng A tự gọi
    }

    [Fact]
    public async Task AnalyzerImpact_LeafNodeWithNoDependencies_ShouldReturnEmptyResult()
    {
        // -- Arrange -- 
        var rootAsset = Guid.NewGuid();
        // Repo trả về đồ thị rỗng, hoặc đồ thị có data nhưng không dính dáng tới rootAsset
        var mockDependencies = new List<AssetAbhaengigkeit>();

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockDependencies));

        // -- Act --
        var result =
            await _service.ImpactAnalysisAsync(rootAsset, AnalysisDirection.Downstream, CancellationToken.None);

        // -- Assert --
        result.IsSuccess.Should().BeTrue();
        result.Value.HasCircularDependency.Should().BeFalse();
        result.Value.TotalAffectedNodes.Should().Be(0);
        result.Value.Nodes.Should().BeEmpty();
        result.Value.Edges.Should().BeEmpty();
    }
}