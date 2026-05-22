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

public class SoftwareAssetServiceTests_GetCriticalHubs
{
    private readonly Mock<ISoftwareAssetRepository> _repoMock;
    private readonly Mock<IUnitOfWork> _unitOfWork;
    private readonly Mock<IValidator<CreateSoftwareAssetRequest>> _validator;
    private readonly Mock<IValidator<UpdateSoftwareAssetRequest>> _validatorUpdate;
    private readonly Mock<IValidator<CreateDependencyRequest>> _validatorDependency;
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetServiceTests_GetCriticalHubs()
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

    #region 1. KỊCH BẢN THẤT BẠI (FAILURE CASES)

    [Fact]
    public async Task GetCriticalHubsAsync_WhenDataUnavailable_ShouldReturnFailureError()
    {
        // Arrange
        _unitOfWork.Setup(u => u.SoftwareAssetRepository)
            .Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                Result<IEnumerable<SoftwareAsset>>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable));

        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(new List<AssetAbhaengigkeit>()));

        // Act
        var result = await _service.GetCriticalHubsAsync(5, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorInfo.Should().Be(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
    }

    #endregion

    #region 2. KỊCH BẢN ĐỒ THỊ ĐẶC BIỆT (GRAPH EDGE CASES)

    [Fact]
    public async Task GetCriticalHubsAsync_WhenSystemHasNoAssets_ShouldReturnEmptyList()
    {
        // Arrange
        _unitOfWork.Setup(u => u.SoftwareAssetRepository)
            .Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(new List<SoftwareAsset>()));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(new List<AssetAbhaengigkeit>()));

        // Act
        var result = await _service.GetCriticalHubsAsync(5, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task GetCriticalHubsAsync_WithDiamondGraph_ShouldNotDoubleCountUsers()
    {
        // Arrange
        // Mô hình: A sập kéo theo cả B và C. Cả B và C cùng kéo theo D.
        // Nếu không chặn trùng tốt, D sẽ bị cộng dồn 2 lần vào Blast Radius của A.
        // -- Arrange -- //

        var webtopAsset = new SoftwareAsset(
            "Webtop Eakte", AssetTyp.Web, AssetKritikalitaet.Hoch, "TEST",
            "dms.intern.local", "Storage Team", "storage@dreif.de", 1000, "TEST"
        );

        var dmsServiceAsset = new SoftwareAsset(
            "dmsService", AssetTyp.API, AssetKritikalitaet.Hoch, "TEST",
            "vorlage.intern.local", "Office Team", "office@dreif.de", 8000, "TEST"
        );

        var AuditServiceAsset = new SoftwareAsset(
            "Audit Service", AssetTyp.DLL, AssetKritikalitaet.Hoch, "TEST",
            "kern.eakte.local", "Core Team", "core@dreif.de", 5000, "TEST"
        );

        var dmsAsset = new SoftwareAsset(
            "DMS DB", AssetTyp.DB, AssetKritikalitaet.Hoch, "TEST",
            "kern.eakte.local", "Core Team", "core@dreif.de", 5000, "TEST"
        );
        var webtopId = webtopAsset.Id;
        var dmsServiceId = dmsServiceAsset.Id;
        var auditServiceId = AuditServiceAsset.Id;
        var dmsAssetId = dmsAsset.Id;
        var assetsList = new List<SoftwareAsset>()
        {
            webtopAsset,
            dmsServiceAsset,
            AuditServiceAsset,
            dmsAsset,
        };
        // 3. Setup Dependencies
        var mockExistingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(webtopId, webtopAsset, dmsServiceId, dmsServiceAsset, "Kern Asset gọi tới eakta dms",
                false),
            new AssetAbhaengigkeit(webtopId, webtopAsset, auditServiceId, AuditServiceAsset,
                "Archiv Service lưu xuống DMS",
                false),
            new AssetAbhaengigkeit(dmsServiceId, dmsServiceAsset, dmsAssetId, dmsAsset, "Archiv Service lưu xuống DMS",
                false),
            new AssetAbhaengigkeit(auditServiceId, AuditServiceAsset, dmsAssetId, dmsAsset,
                "Archiv Service lưu xuống DMS", false)
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository)
            .Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(assetsList));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockExistingDependencies));

        // Act
        var result = await _service.GetCriticalHubsAsync(4, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        var hubA = result.Value.First(h => h.AssetId == dmsAssetId);

        int gesamteBetroffeneNutzer = 1000 + 8000 + 5000 + 5000;
        // Tổng số user unique = 10 + 20 + 30 + 40 = 100
        hubA.BlastRadiusUsers.Should().Be(gesamteBetroffeneNutzer);
        hubA.ImpactSystemCount.Should().Be(3); // Kéo theo đúng 3 hệ thống (B, C, D)
        hubA.GlobalImpactPercent.Should().Be(100);
    }

    [Fact]
    public async Task GetCriticalHubsAsync_WithCyclicGraph_ShouldHandleGracefullyWithoutLooping()
    {
        // Arrange
        var webtopAsset = new SoftwareAsset(
            "Webtop Eakte", AssetTyp.Web, AssetKritikalitaet.Hoch, "TEST",
            "dms.intern.local", "Storage Team", "storage@dreif.de", 1000, "TEST"
        );

        var dmsServiceAsset = new SoftwareAsset(
            "dmsService", AssetTyp.API, AssetKritikalitaet.Hoch, "TEST",
            "vorlage.intern.local", "Office Team", "office@dreif.de", 8000, "TEST"
        );

        var auditServiceAsset = new SoftwareAsset(
            "Audit Service", AssetTyp.DLL, AssetKritikalitaet.Hoch, "TEST",
            "kern.eakte.local", "Core Team", "core@dreif.de", 5000, "TEST"
        );

        var assets = new List<SoftwareAsset>
        {
            webtopAsset,
            dmsServiceAsset,
            auditServiceAsset,
        };
        var webtopId = webtopAsset.Id;
        var dmsServiceId = dmsServiceAsset.Id;
        var auditServiceId = auditServiceAsset.Id;
        var mockExistingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(webtopId, webtopAsset, dmsServiceId, dmsServiceAsset, "Kern Asset gọi tới eakta dms",
                false),
            new AssetAbhaengigkeit(dmsServiceId, dmsServiceAsset, auditServiceId, auditServiceAsset,
                "Archiv Service lưu xuống DMS",
                false),
            new AssetAbhaengigkeit(auditServiceId, auditServiceAsset, webtopId, webtopAsset,
                "Archiv Service lưu xuống DMS",
                false),
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository)
            .Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(assets));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockExistingDependencies));

        // Act
        var action = async () => await _service.GetCriticalHubsAsync(10, CancellationToken.None);

        // Assert
        var result = await action.Should().NotThrowAsync();
        result.Subject.IsSuccess.Should().BeTrue();

        var hubA = result.Subject.Value.First(h => h.AssetId == webtopId);
        hubA.BlastRadiusUsers.Should().Be(1000 + 8000 + 5000);
        hubA.ImpactSystemCount.Should().Be(2);
    }

    #endregion

    #region 3. KỊCH BẢN THUẬT TOÁN SẮP XẾP & ĐIỀU KIỆN (SORTING & TOP N)

    [Fact]
    public async Task GetCriticalHubsAsync_ShouldSortByMultiplePrioritiesCorrectly()
    {
        // -- Arrange --
        // Tạo 3 Hub độc lập 

        // Hub 1: 10,000 user, kéo theo 2 hệ thống con, Kritikalitaet = Mittel
        var hub1 = new SoftwareAsset("Hub 1", AssetTyp.API, AssetKritikalitaet.Mittel, "TEST", "h1", "T", "t@d.de",
            10000, "TEST");
        var child1A = new SoftwareAsset("C1A", AssetTyp.API, AssetKritikalitaet.Niedrig, "TEST", "c1", "T", "t@d.de", 0,
            "TEST");
        var child1B = new SoftwareAsset("C1B", AssetTyp.API, AssetKritikalitaet.Niedrig, "TEST", "c2", "T", "t@d.de", 0,
            "TEST");

        // Hub 2: 10,000 user, kéo theo 1 hệ thống con (Thua Hub 1 ở số hệ thống), Kritikalitaet = Hoch
        var hub2 = new SoftwareAsset("Hub 2", AssetTyp.API, AssetKritikalitaet.Hoch, "TEST", "h2", "T", "t@d.de", 10000,
            "TEST");
        var child2A = new SoftwareAsset("C2A", AssetTyp.API, AssetKritikalitaet.Mittel, "TEST", "c3", "T", "t@d.de", 0,
            "TEST");

        // Hub 3: 10,000 user, kéo theo 1 hệ thống con (Bằng Hub 2), nhưng Kritikalitaet = Kritisch (Thắng Hub 2 ở độ ưu tiên)
        var hub3 = new SoftwareAsset("Hub 3", AssetTyp.API, AssetKritikalitaet.Kritisch, "TEST", "h3", "T", "t@d.de",
            10000, "TEST");
        var child3A = new SoftwareAsset("C3A", AssetTyp.API, AssetKritikalitaet.Hoch, "TEST", "c4", "T", "t@d.de", 0,
            "TEST");

        var assets = new List<SoftwareAsset> { hub1, child1A, child1B, hub2, child2A, hub3, child3A };

        var mockDependencies = new List<AssetAbhaengigkeit>
        {
            // Hub 1 sập kéo theo 2 child (Tổng user = 10000, ImpactCount = 2, Kritikalitaet = 2)
            new(child1A.Id, child1A, hub1.Id, hub1, "Dep", false),
            new(child1B.Id, child1B, hub1.Id, hub1, "Dep", false),

            // Hub 2 sập kéo theo 1 child (Tổng user = 10000, ImpactCount = 1, Kritikalitaet = 3)
            new(child2A.Id, child2A, hub2.Id, hub2, "Dep", false),

            // Hub 3 sập kéo theo 1 child (Tổng user = 10000, ImpactCount = 1, Kritikalitaet = 4)
            new(child3A.Id, child3A, hub3.Id, hub3, "Dep", false),
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(assets));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockDependencies));

        // -- Act --
        var result = await _service.GetCriticalHubsAsync(3, CancellationToken.None);

        // -- Assert --
        result.IsSuccess.Should().BeTrue();
        var orderedResult = result.Value;

        // Lúc này cả 3 Hub đều có Blast Radius là 10,000 user. Thuật toán bắt buộc phải xét tiếp:
        orderedResult[0].AssetId.Should().Be(hub1.Id); // Hạng 1: Vì có Impact Count = 2 (cao nhất)
        orderedResult[1].AssetId.Should()
            .Be(hub3.Id); // Hạng 2: Impact Count = 1 (bằng hub2), nhưng Kritikalitaet là Kritisch (4 > 3)
        orderedResult[2].AssetId.Should()
            .Be(hub2.Id); // Hạng 3: Bị Hub 3 vượt mặt ở phút chót vì Kritikalitaet thấp hơn
    }

    [Fact]
    public async Task GetCriticalHubsAsync_WithTopNParameter_ShouldLimitResultCount()
    {
        // Arrange
        // Arrange
        var webtopAsset = new SoftwareAsset(
            "Webtop Eakte", AssetTyp.Web, AssetKritikalitaet.Hoch, "TEST",
            "dms.intern.local", "Storage Team", "storage@dreif.de", 1000, "TEST"
        );

        var dmsServiceAsset = new SoftwareAsset(
            "dmsService", AssetTyp.API, AssetKritikalitaet.Hoch, "TEST",
            "vorlage.intern.local", "Office Team", "office@dreif.de", 8000, "TEST"
        );

        var auditServiceAsset = new SoftwareAsset(
            "Audit Service", AssetTyp.DLL, AssetKritikalitaet.Hoch, "TEST",
            "kern.eakte.local", "Core Team", "core@dreif.de", 5000, "TEST"
        );

        var assets = new List<SoftwareAsset>
        {
            webtopAsset,
            dmsServiceAsset,
            auditServiceAsset,
        };
        var webtopId = webtopAsset.Id;
        var dmsServiceId = dmsServiceAsset.Id;
        var auditServiceId = auditServiceAsset.Id;
        var mockExistingDependencies = new List<AssetAbhaengigkeit>
        {
            new AssetAbhaengigkeit(webtopId, webtopAsset, dmsServiceId, dmsServiceAsset, "Kern Asset gọi tới eakta dms",
                false),
            new AssetAbhaengigkeit(dmsServiceId, dmsServiceAsset, auditServiceId, auditServiceAsset,
                "Archiv Service lưu xuống DMS",
                false),
        };

        _unitOfWork.Setup(u => u.SoftwareAssetRepository).Returns(_repoMock.Object);
        _repoMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<IEnumerable<SoftwareAsset>>.Success(assets));
        _repoMock.Setup(r => r.GetAllDependencyGraphDataAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<List<AssetAbhaengigkeit>>.Success(mockExistingDependencies));

        // Act
        var result = await _service.GetCriticalHubsAsync(topN: 2, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().HaveCount(2); // Yêu cầu topN = 2 thì mảng trả về bắt buộc chỉ có 2 phần tử
    }
}

#endregion