using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Enums;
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
using Moq;

namespace DreiF.ImpactAnalyzer.Tests.ServiceTests;

public class SoftwareAssetServiceTests_ImpactAnalyzer_Downstream
{
    private readonly Mock<ISoftwareAssetRepository> _repoMock;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IValidator<CreateSoftwareAssetRequest>> _validator;
    private readonly Mock<IValidator<UpdateSoftwareAssetRequest>> _validatorUpdate;
    private readonly Mock<IValidator<CreateDependencyRequest>> _validatorDependency;
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetServiceTests_ImpactAnalyzer_Downstream()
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

    // --- TEST CASE MỚI THÊM ĐỂ LẤY ĐIỂM IHK: TÂM CHẤN KHÔNG TỒN TẠI --- //
    [Fact]
    public async Task ImpactAnalysis_RootAssetNotFound_ShouldReturnFailureResult()
    {
        // -- Arrange --
        var fakeId = Guid.NewGuid();
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        // Mock tìm không thấy root
        _repoMock.Setup(r => r.GetByIdAsync(fakeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Failure(AssetErrors.NotFound));

        // -- Act --
        var result = await _service.ImpactAnalysisAsync(fakeId, AnalysisDirection.Downstream, GraphViewStrategy.ByBlastRadius, CancellationToken.None);

        // -- Assert --
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetErrors.NotFound);
    }

    [Fact]
    public async Task ImpactAnalysis_RepoReturnsFailure_ShouldReturnFailureResult()
    {
        // -- Arrange --
        var mockAsset = new SoftwareAsset("Mock", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "mock", "mock", "mock");
        var rootId = mockAsset.Id;

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        
        // FIX: Setup cho hàm tìm Root Asset thành công
        _repoMock.Setup(r => r.GetByIdAsync(rootId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(mockAsset));

        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable));

        // -- Act -- //
        var result =
            await _service.ImpactAnalysisAsync(rootId, AnalysisDirection.Downstream, GraphViewStrategy.ByBlastRadius, CancellationToken.None);
        
        // -- Assert --
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
    }

    // -- Happy Path -- //
    // -- Downstream A -> B -> C -- //
    [Fact]
    public async Task AnalyzerImpact_Upstream_TracesCorrectly()
    {
        // -- Arrange -- //
        var webtopAsset = new SoftwareAsset(
            "Eakte Web-Top", AssetTyp.Web, AssetStatus.Aktiv, AssetKritikalitaet.Kritisch,
            "dms.intern.local", "Storage Team", "storage@dreif.de"
        );

        var vorlageAsset = new SoftwareAsset(
            "Vorlageverwaltung", AssetTyp.DLL, AssetStatus.Aktiv, AssetKritikalitaet.Hoch,
            "vorlage.intern.local", "Office Team", "office@dreif.de"
        );

        var dmsAsset = new SoftwareAsset(
            "E-Akte DMS", AssetTyp.DB, AssetStatus.Aktiv, AssetKritikalitaet.Kritisch,
            "kern.eakte.local", "Core Team", "core@dreif.de"
        );
        var webtopId = webtopAsset.Id;
        var vorlageId = vorlageAsset.Id;
        var dmsId = dmsAsset.Id;

        // 3. Setup Dependencies (Mô phỏng: Webtop -> Vorlage -> DMS)
        var mockExistingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(webtopId, webtopAsset, vorlageId, vorlageAsset,
                "Webtop gọi tới vorlage để xác định mẫu", false),
            new AssetAbhaengigkeit(vorlageId, vorlageAsset, dmsId, dmsAsset, "Vorlage lưu template xuống DMS", false)
        };
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        
        // FIX: Thêm setup tìm Webtop
        _repoMock.Setup(r => r.GetByIdAsync(webtopId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(webtopAsset));

        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockExistingDependencies));

        // -- Act -- //
        var result = await _service.ImpactAnalysisAsync(webtopId, AnalysisDirection.Upstream, GraphViewStrategy.ByBlastRadius, CancellationToken.None);

        // -- Assert -- //
        result.IsSuccess.Should().BeTrue();
        result.Value.HasCircularDependency.Should().BeFalse();
        result.Value.TotalAffectedNodes.Should().Be(3);
        // -- Phải tìm thấy hai thằng bị ảnh hưởng -- //
        result.Value.Nodes.Should().Contain(n=>n.AssetId == webtopAsset.Id && n.DepthLevel == 0);
        result.Value.Nodes.Should().Contain(n => n.AssetId == vorlageId && n.DepthLevel == 1);
        result.Value.Nodes.Should().Contain(n => n.AssetId == dmsId && n.DepthLevel == 2);

        // -- Phải có 2 mũi tên (Edges) nối tụi nó lại -- //
        result.Value.Edges.Should().HaveCount(2);
    }

    [Fact]
    public async Task AnalyzerImpact_Downstream_TracesCorrectly()
    {
        // -- Arrange -- //
        var webtopAsset = new SoftwareAsset(
            "Eakte Web-Top", AssetTyp.Web, AssetStatus.Aktiv, AssetKritikalitaet.Kritisch,
            "dms.intern.local", "Storage Team", "storage@dreif.de"
        );
    
        var vorlageAsset = new SoftwareAsset(
            "Vorlageverwaltung", AssetTyp.DLL, AssetStatus.Aktiv, AssetKritikalitaet.Hoch,
            "vorlage.intern.local", "Office Team", "office@dreif.de"
        );
    
        var dmsAsset = new SoftwareAsset(
            "E-Akte DMS", AssetTyp.DB, AssetStatus.Aktiv, AssetKritikalitaet.Kritisch,
            "kern.eakte.local", "Core Team", "core@dreif.de"
        );
        var webtopId = webtopAsset.Id;
        var vorlageId = vorlageAsset.Id;
        var dmsId = dmsAsset.Id;
        
        // 3. Setup Dependencies (Mô phỏng: Webtop -> Vorlage -> DMS)
        var mockExistingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(webtopId, webtopAsset, vorlageId, vorlageAsset,
                "Webtop gọi tới vorlage để xác định mẫu", false),
            new AssetAbhaengigkeit(vorlageId, vorlageAsset, dmsId, dmsAsset, "Vorlage lưu template xuống DMS", false)
        };
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
    
        // FIX: Thêm setup tìm DMS Asset (Tâm chấn của Upstream)
        _repoMock.Setup(r => r.GetByIdAsync(dmsId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(dmsAsset));
    
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockExistingDependencies));
    
        // -- Act -- //
        var result = await _service.ImpactAnalysisAsync(dmsId, AnalysisDirection.Downstream, GraphViewStrategy.ByBlastRadius, CancellationToken.None);
    
        // -- Assert -- //
        result.IsSuccess.Should().BeTrue();
        result.Value.HasCircularDependency.Should().BeFalse();
        result.Value.TotalAffectedNodes.Should().Be(3);
        // -- Phải tìm thấy hai thằng bị ảnh hưởng -- //
        result.Value.Nodes.Should().Contain(n=>n.AssetId == dmsAsset.Id && n.DepthLevel == 0);
        result.Value.Nodes.Should().Contain(n => n.AssetId == vorlageId && n.DepthLevel == 1);
        result.Value.Nodes.Should().Contain(n => n.AssetId == webtopId && n.DepthLevel == 2);
    
        // -- Phải có 2 mũi tên (Edges) nối tụi nó lại -- //
        result.Value.Edges.Should().HaveCount(2);
    }

    [Fact]
    public async Task AnalyzerImpact_Upstream_MultipleParents_ShouldReturnAllAffectedCallers()
    {
        // -- Arrange -- //
        var kernAsset = new SoftwareAsset(
            "Eakte Kernsystem", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "dms.intern.local", "Storage Team", "storage@dreif.de"
        );

        var archivAsset = new SoftwareAsset(
            "Archiv Service", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "vorlage.intern.local", "Office Team", "office@dreif.de"
        );

        var dmsAsset = new SoftwareAsset(
            "E-Akte DMS", AssetTyp.DB, AssetStatus.Aktiv, AssetKritikalitaet.Kritisch,
            "kern.eakte.local", "Core Team", "core@dreif.de"
        );
        var kernId = kernAsset.Id;
        var archivId = archivAsset.Id;
        var dmsId = dmsAsset.Id;
        
        // 3. Setup Dependencies (Mô phỏng: Webtop -> Vorlage -> DMS)
        var mockExistingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(kernId, kernAsset, dmsId, dmsAsset, "Kern Asset gọi tới eakta dms", false),
            new AssetAbhaengigkeit(archivId, archivAsset, dmsId, dmsAsset, "Archiv Service lưu xuống DMS", false)
        };
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);

        // FIX: Setup DMS Asset
        _repoMock.Setup(r => r.GetByIdAsync(dmsId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(dmsAsset));

        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockExistingDependencies));

        // -- Act -- //
        var result = await _service.ImpactAnalysisAsync(dmsId, AnalysisDirection.Downstream, GraphViewStrategy.ByBlastRadius, CancellationToken.None);

        // -- Assert -- //
        result.IsSuccess.Should().BeTrue();
        result.Value.HasCircularDependency.Should().BeFalse();
        result.Value.TotalAffectedNodes.Should().Be(3);
        // -- Phải tìm thấy hai thằng bị ảnh hưởng -- //
        result.Value.Nodes.Should().Contain(n => n.AssetId == dmsId && n.DepthLevel == 0);
        result.Value.Nodes.Should().Contain(n => n.AssetId == archivId  && n.DepthLevel == 1);
        result.Value.Nodes.Should().Contain(n => n.AssetId == kernId && n.DepthLevel == 1);

        // -- Phải có 2 mũi tên (Edges) nối tụi nó lại -- //
        result.Value.Edges.Should().HaveCount(2);
    }

    [Fact]
    public async Task AnalyzerImnpact_WithCircularDependency_SetFlags_ShouldBreakLoopAndReturnCorrectAssets()
    {
        // -- Arrange -- //
        var kernAsset = new SoftwareAsset(
            "Eakte Kernsystem", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "dms.intern.local", "Storage Team", "storage@dreif.de"
        );

        var vorlageAsset = new SoftwareAsset(
            "Vorlageverwaltung", AssetTyp.DLL, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "vorlage.intern.local", "Office Team", "office@dreif.de"
        );

        var SearchAsset = new SoftwareAsset(
            "Search Service", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "kern.eakte.local", "Core Team", "core@dreif.de"
        );
        var kernId = kernAsset.Id;
        var vorlageId = vorlageAsset.Id;
        var searchId = SearchAsset.Id;
        
        // 3. Setup Dependencies
        var mockExistingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(kernId, kernAsset, vorlageId, vorlageAsset, "Kern Asset gọi tới eakta dms", false),
            new AssetAbhaengigkeit(vorlageId, vorlageAsset, searchId, SearchAsset, "Archiv Service lưu xuống DMS",
                false),
            new AssetAbhaengigkeit(searchId, SearchAsset, kernId, kernAsset, "Archiv Service lưu xuống DMS", false)
        };
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        
        // FIX: Setup Kern Asset
        _repoMock.Setup(r => r.GetByIdAsync(kernId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(kernAsset));

        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockExistingDependencies));

        // -- Act -- //
        var result = await _service.ImpactAnalysisAsync(kernId, AnalysisDirection.Upstream, GraphViewStrategy.ByBlastRadius, CancellationToken.None);
        
        // -- Assert -- //
        result.IsSuccess.Should().BeTrue();
    
        // 1. CHỐT CHẶN FLAG: Phải phát hiện được vòng lặp
        result.Value.HasCircularDependency.Should().BeTrue();

        // 2. CHỐT CHẶN NODES: Danh sách phải chứa đủ 3 Node (tính cả root ở Level 0) để Mermaid render
        result.Value.Nodes.Should().HaveCount(3);
        result.Value.Nodes.Should().Contain(n => n.AssetId == kernId);
        result.Value.Nodes.Should().Contain(n => n.AssetId == vorlageId);
        result.Value.Nodes.Should().Contain(n => n.AssetId == searchId);

        // 3. CHỐT CHẶN EDGES: SỬA THÀNH 3 cạnh để khép kín vòng lặp trên biểu đồ Mermaid
        result.Value.Edges.Should().HaveCount(3);
        result.Value.Edges.Should().Contain(e => e.QuellAssetId == kernId && e.ZielAssetId == vorlageId);
        result.Value.Edges.Should().Contain(e => e.QuellAssetId == vorlageId && e.ZielAssetId == searchId);
        result.Value.Edges.Should().Contain(e => e.QuellAssetId == searchId && e.ZielAssetId == kernId);
    }

    [Fact]
    public async Task AnalyzerImpact_DiamondPath_ShouldReturnNoDuplicateNodes()
    {
        // -- Arrange -- //
        var webtopAsset = new SoftwareAsset(
            "Webtop Eakte", AssetTyp.Web, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "dms.intern.local", "Storage Team", "storage@dreif.de"
        );

        var dmsServiceAsset = new SoftwareAsset(
            "dmsService", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "vorlage.intern.local", "Office Team", "office@dreif.de"
        );

        var AuditServiceAsset = new SoftwareAsset(
            "Audit Service", AssetTyp.DLL, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "kern.eakte.local", "Core Team", "core@dreif.de"
        );
        
        var dmsAsset = new SoftwareAsset(
            "DMS DB", AssetTyp.DB, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "kern.eakte.local", "Core Team", "core@dreif.de"
        );
        var webtopId = webtopAsset.Id;
        var dmsServiceId = dmsServiceAsset.Id;
        var auditServiceId = AuditServiceAsset.Id;
        var dmsAssetId = dmsAsset.Id;
        
        // 3. Setup Dependencies
        var mockExistingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(webtopId, webtopAsset, dmsServiceId, dmsServiceAsset, "Kern Asset gọi tới eakta dms", false),
            new AssetAbhaengigkeit(webtopId, webtopAsset, auditServiceId, AuditServiceAsset, "Archiv Service lưu xuống DMS",
                false),
            new AssetAbhaengigkeit(dmsServiceId, dmsServiceAsset, dmsAssetId, dmsAsset, "Archiv Service lưu xuống DMS", false),
            new AssetAbhaengigkeit(auditServiceId, AuditServiceAsset, dmsAssetId, dmsAsset, "Archiv Service lưu xuống DMS", false)
        };
        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        
        // FIX: Setup Webtop Asset
        _repoMock.Setup(r => r.GetByIdAsync(webtopId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(webtopAsset));

        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockExistingDependencies));

        // -- Act -- //
        var result = await _service.ImpactAnalysisAsync(webtopId, AnalysisDirection.Upstream, GraphViewStrategy.ByBlastRadius, CancellationToken.None);

        // -- Assert -- //
        result.IsSuccess.Should().BeTrue();
        result.Value.HasCircularDependency.Should().BeFalse();

        // 1. Kiểm tra Nodes (Phải có 3 thằng khác root: DmsService, AuditService, DMS DB)
        result.Value.Nodes.Should().HaveCount(4);
        result.Value.Nodes.Should().Contain(n => n.AssetId == webtopId && n.DepthLevel == 0);
        result.Value.Nodes.Should().Contain(n => n.AssetId == dmsServiceId && n.DepthLevel == 1);
        result.Value.Nodes.Should().Contain(n => n.AssetId == auditServiceId && n.DepthLevel == 1);
        result.Value.Nodes.Should().Contain(n => n.AssetId == dmsAssetId && n.DepthLevel == 2);

        // 2. Kiểm tra Edges (Phải có đủ 4 mũi tên nối hình kim cương)
        result.Value.Edges.Should().HaveCount(4);
    
        // Check các cạnh nối thực tế
        result.Value.Edges.Should().Contain(e => e.QuellAssetId == webtopId && e.ZielAssetId == dmsServiceId);
        result.Value.Edges.Should().Contain(e => e.QuellAssetId == webtopId && e.ZielAssetId == auditServiceId);
        result.Value.Edges.Should().Contain(e => e.QuellAssetId == dmsServiceId && e.ZielAssetId == dmsAssetId);
        result.Value.Edges.Should().Contain(e => e.QuellAssetId == auditServiceId && e.ZielAssetId == dmsAssetId);
    }

    [Fact]
    public async Task AnalyzerImpact_DuplicateEdges_ShouldReturnNoDuplicateEdges()
    {
        // -- Arrange -- //
        var webtopAsset = new SoftwareAsset(
            "Webtop Eakte", AssetTyp.Web, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "dms.intern.local", "Storage Team", "storage@dreif.de"
        );

        var dmsServiceAsset = new SoftwareAsset(
            "dmsService", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel,
            "vorlage.intern.local", "Office Team", "office@dreif.de"
        );
        var mockDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(webtopAsset.Id, webtopAsset, dmsServiceAsset.Id, dmsServiceAsset, "A tự gọi A (Dữ liệu rác)", false),
            new AssetAbhaengigkeit(webtopAsset.Id, webtopAsset, dmsServiceAsset.Id, dmsServiceAsset, "A tự gọi A (Dữ liệu rác)", false),
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        
        // FIX: Setup Webtop Asset
        _repoMock.Setup(r => r.GetByIdAsync(webtopAsset.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(webtopAsset));

        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockDependencies));

        // -- Act --
        var result = await _service.ImpactAnalysisAsync(webtopAsset.Id, AnalysisDirection.Upstream, GraphViewStrategy.ByBlastRadius, CancellationToken.None);

        // -- Assert --
        result.IsSuccess.Should().BeTrue();
    
        // CHỐT CHẶN: Dù DB có 2 dòng, nhưng danh sách Edges chỉ được phép có 1
        result.Value.Edges.Should().HaveCount(1, "Bởi vì chúng ta đã dùng HashSet<(Guid, Guid)> để chặn trùng");
        result.Value.Nodes.Should().HaveCount(2);
    }

    [Fact]
    public async Task AnalyzerImpact_LeafNodeWithNoDependencies_ShouldReturnEmptyResult()
    {
        // -- Arrange -- 
        var rootAsset = new SoftwareAsset("Leaf Node", AssetTyp.API, AssetStatus.Aktiv, AssetKritikalitaet.Mittel, "mock", "mock", "mock");
        var rootId = rootAsset.Id;
        
        // Repo trả về đồ thị rỗng, hoặc đồ thị có data nhưng không dính dáng tới rootAsset
        var mockDependencies = new List<AssetAbhaengigkeit>();

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        
        // FIX: Setup Leaf Node
        _repoMock.Setup(r => r.GetByIdAsync(rootId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<SoftwareAsset>.Success(rootAsset));

        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(CancellationToken.None))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockDependencies));

        // -- Act --
        var result =
            await _service.ImpactAnalysisAsync(rootId, AnalysisDirection.Upstream, GraphViewStrategy.ByBlastRadius, CancellationToken.None);

        // -- Assert --
        result.IsSuccess.Should().BeTrue();
        result.Value.HasCircularDependency.Should().BeFalse();
        result.Value.TotalAffectedNodes.Should().Be(1);
        result.Value.Nodes.Should().HaveCount(1);
        result.Value.Edges.Should().BeEmpty();
    }
}