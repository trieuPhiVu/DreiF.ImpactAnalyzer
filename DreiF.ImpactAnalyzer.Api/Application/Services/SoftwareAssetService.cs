using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.KritikalitaetDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Enums;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Domain.Common;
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
    private readonly IValidator<CreateSoftwareAssetRequest> _createSoftwareAssetValidator;
    private readonly IValidator<UpdateSoftwareAssetRequest> _updateSoftwareAssetValidator;
    private readonly IValidator<CreateDependencyRequest> _createDependencyValidator;

    public SoftwareAssetService(IUnitOfWork unitOfWork,
        IValidator<CreateSoftwareAssetRequest> createSoftwareAssetValidator,
        IValidator<UpdateSoftwareAssetRequest> updateSoftwareAssetValidator,
        IValidator<CreateDependencyRequest> createDependencyValidator)
    {
        _unitOfWork = unitOfWork;
        _createSoftwareAssetValidator = createSoftwareAssetValidator;
        _updateSoftwareAssetValidator = updateSoftwareAssetValidator;
        _createDependencyValidator = createDependencyValidator;
    }

    public async Task<Result<SoftwareAssetDetailDto>> GetAssetDetailsByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return Result<SoftwareAssetDetailDto>.Failure(AssetErrors.InvalidId);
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

    public async Task<Result<List<SoftwareAssetResponseDto>>> GetAllAssetsAsync(AssetFilterDto filter)
    {
        var criteria = new AssetFilterCriteria(
            filter.Bezeichnung,
            filter.Typ,
            filter.Status,
            filter.Kritikalitaet,
            filter.SystemGruppe,
            filter.VerantwortlicherEmail,
            filter.AuditBeforeDate,
            filter.MinBetroffeneNutzer);
        var assets = await _unitOfWork.SoftwareAssetRepository.GetAllAsync(criteria);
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

    public async Task<Result<Guid>> CreateAssetAsync(CreateSoftwareAssetRequest request,
        CancellationToken cancellationToken)
    {
        // -- Kêu validator ra xét dto -- //
        var resultValidator = await _createSoftwareAssetValidator.ValidateAsync(request, cancellationToken);
        if (!resultValidator.IsValid)
        {
            var errors = resultValidator.Errors.Select(e => new Error(e.PropertyName, e.ErrorMessage)).ToArray();
            return ValidationResult<Guid>.WithErrors(errors);
        }

        // -- kiểm tra xem id dependencies có tồn tại trong hệ thống không -- //
        // -- BUG: N + 1 query -- //
        if (request.InitialDependencyIds != null && request.InitialDependencyIds.Any())
        {
            foreach (var dependency in request.InitialDependencyIds)
            {
                var existsResult = await _unitOfWork.SoftwareAssetRepository.ExistsAsync(dependency, cancellationToken);
                if (!existsResult.Value)
                {
                    return Result<Guid>.Failure($"Asset phụ thuộc với ID {dependency} không tồn tại",
                        AssetErrors.NotFound);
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

    public async Task<Result> UpdateAssetAsync(UpdateSoftwareAssetRequest request, CancellationToken cancellationToken)
    {
        // -- kiểm tra đầu vào dto bằng validation -- // 
        var resultValidator = await _updateSoftwareAssetValidator.ValidateAsync(request, cancellationToken);
        if (!resultValidator.IsValid)
        {
            var errors = resultValidator.Errors.Select(e => new Error(e.PropertyName, e.ErrorMessage)).ToArray();
            return ValidationResult.WithErrors(errors);
        }

        // -- lấy thông tin chi tiết của Asset bao gồm chuỗi phụ thuộc Ausgehen (những thằng Asset cần để chạy) -- //
        var assetResult =
            await _unitOfWork.SoftwareAssetRepository.GetByIdWithDependenciesAsync(request.Id, cancellationToken);
        if (!assetResult.IsSuccess)
        {
            return Result.Failure(AssetErrors.NotFound);
        }

        // -- cập nhật các thông tin meta data cơ bản -- //
        assetResult.Value!.UpdateMetaDataDetails(request.Bezeichnung, request.Typ, request.Status,
            request.Kritikalitaet, request.SystemGruppe,
            request.TechnischerPfad, request.Verantwortlicher, request.VerantwortlicherEmail,
            request.BetroffeneNutzerZahl, request.Kundensegment);

        // -- Xử lý Delta Dependency -- //
        var currentDependencies = assetResult.Value.AusgehendeAbhaengigkeiten.ToList();
        var currentDependencyIds = currentDependencies.Select(a => a.ZielAssetId).ToList();
        var newDependencyIds = request.DependencyIds.Count > 0 ? request.DependencyIds : new List<Guid>();

        // -- Dựa vào list phụ thuộc Ausgehen và list truyền vào -- //
        // -- Xác định được dependency thêm và xóa thông qua phép hiệu của tập hợp Set -- //
        // -- idToRemove = currentDependencyIds EXCEPT newDependencyIds -- //
        var idsToRemove = currentDependencyIds.Except(newDependencyIds).ToList();
        if (idsToRemove.Any())
        {
            var dependenciesToRemove = currentDependencies.Where(a => idsToRemove.Contains(a.ZielAssetId)).ToList();
            _unitOfWork.SoftwareAssetRepository.RemoveDependencies(dependenciesToRemove);
        }

        // -- idToAdd = newDependencyIds EXCEPT currentDependencyIds -- //
        var idsToAdd = newDependencyIds.Except(currentDependencyIds).ToList();
        if (idsToAdd.Any())
        {
            // -- Kiểm tra những thằng được thêm có tồn tại không -- //
            foreach (var targetId in idsToAdd)
            {
                var existsResult = await _unitOfWork.SoftwareAssetRepository.ExistsAsync(targetId, cancellationToken);
                if (!existsResult.Value)
                {
                    return Result.Failure(AssetErrors.NotFound);
                }
            }

            // -- Khởi tạo phụ thuộc cho những thằng mới -- //
            var newDependencies = idsToAdd.Select(targetId => new AssetAbhaengigkeit(
                assetResult.Value.Id,
                targetId,
                "Updated via delta logic",
                false)).ToList();
            _unitOfWork.SoftwareAssetRepository.AddDependencies(newDependencies);
        }

        // -- thực thi SaveChanges() -- //
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteAssetAsync(Guid id, CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            return Result.Failure(AssetErrors.InvalidId);
        }

        // -- Tìm thằng Asset cần xóa -- //
        var assetResult = await _unitOfWork.SoftwareAssetRepository.GetByIdWithDeletedAsync(id, cancellationToken);
        if (!assetResult.IsSuccess)
        {
            return Result.Failure(AssetErrors.NotFound);
        }

        if (assetResult.Value.IsDeleted)
        {
            return Result.Failure(AssetErrors.AlreadyDeleted);
        }

        // -- Kiểm tra xem có thằng nào đang phụ thuộc hướng trong không -- //
        var allowResult =
            await _unitOfWork.SoftwareAssetRepository.HasEingehendeDependenciesAsync(id, cancellationToken);
        if (!allowResult.IsSuccess)
        {
            return Result.Failure(AssetErrors.HasEingehendeDependencies);
        }

        // -- Thực hiện lệnh xóa -- //
        _unitOfWork.SoftwareAssetRepository.Delete(assetResult.Value);
        // -- Thực thi -- //
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<ImpactAnalysisReportDto>> ImpactAnalysisAsync(Guid quellAssetId,
        AnalysisDirection direction,
        GraphViewStrategy strategy,
        CancellationToken cancellationToken)
    {
        if (quellAssetId == Guid.Empty)
        {
            return Result<ImpactAnalysisReportDto>.Failure(AssetErrors.InvalidId);
        }

        // -- Tìm thằng Asset root -- //
        var assetResult = await _unitOfWork.SoftwareAssetRepository.GetByIdAsync(quellAssetId, cancellationToken);
        if (!assetResult.IsSuccess)
        {
            return Result<ImpactAnalysisReportDto>.Failure(AssetErrors.NotFound);
        }

        var rootAsset = assetResult.Value;
        // 1. Hốt data từ Repo
        var allDependencies =
            await _unitOfWork.SoftwareAssetRepository.GetAllDependencyGraphDataAsync(cancellationToken);
        if (!allDependencies.IsSuccess)
        {
            return Result<ImpactAnalysisReportDto>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
        }

        // 2. Tạo Lookup (Bản đồ)
        ILookup<Guid, AssetAbhaengigkeit> assetAbhaengigkeiten;
        if (direction == AnalysisDirection.Downstream)
        {
            assetAbhaengigkeiten = allDependencies.Value.ToLookup(a => a.QuellAssetId);
        }
        else
        {
            assetAbhaengigkeiten = allDependencies.Value.ToLookup(a => a.ZielAssetId);
        }

        // 3. Khởi tạo ReportDto & HashSet
        var report = new ImpactAnalysisReportDto()
        {
            RootAssetId = quellAssetId,
            AnalysisDirection = direction,
        };
        // -- Thêm thằng tâm chấn trước khi gọi đệ quy -- //
        // -- Vì đệ quy chỉ chứa những thằng con -- //
        report.Nodes.Add(new ImpactedNodeDto()
        {
            AssetId = rootAsset.Id,
            AssetName = rootAsset.Bezeichnung,
            Type = rootAsset.Typ.ToString(),
            SystemGruppe = rootAsset.SystemGruppe,
            Status = rootAsset.Status.ToString(),
            Kritikalitaet = rootAsset.Kritikalitaet.ToString(),
            BetroffeneNutzerZahl = rootAsset.BetroffeneNutzerZahl,
            Kundensegment = rootAsset.Kundensegment,
            Verantwortlicher = rootAsset.Verantwortlicher,
            VerantwortlicherEmail = rootAsset.VerantwortlicherEmail,
            DepthLevel = 0 // Tâm chấn thì nằm ở Level 0
        });
        // 4. Gọi hàm đệ quy: RunDfs(rootId, currentDepth, visited, report)
        DfsIterativeEngineImpact(quellAssetId, report, assetAbhaengigkeiten, direction);

        // -- Tính tooán Risk -- //
        report.UpdateSummary();

        // -- Sinh ra biểu đồ mermaid -- //
        report.MermaidMarkup = MermaidGenerator.GenerateGraph(report, strategy);
        // 5. Trả về Result.Success(report)
        return Result<ImpactAnalysisReportDto>.Success(report);
    }

    public async Task<Result<DependencyEdgeDto>> CreateDependencyAsync(CreateDependencyRequest request,
        CancellationToken ct)
    {
        // -- kiểm tra đầu vào dto bằng validation -- // 
        var resultValidator = await _createDependencyValidator.ValidateAsync(request, ct);
        if (!resultValidator.IsValid)
        {
            var errors = resultValidator.Errors.Select(e => new Error(e.PropertyName, e.ErrorMessage)).ToArray();
            return ValidationResult<DependencyEdgeDto>.WithErrors(errors);
        }

        // 1. Hốt data từ Repo
        var allDependencies =
            await _unitOfWork.SoftwareAssetRepository.GetAllDependencyGraphDataAsync(ct);
        if (!allDependencies.IsSuccess)
        {
            return Result<DependencyEdgeDto>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
        }

        // -- Tạo bảng đồ look up trên ram -- //
        var assetAbhaengigkeiten = allDependencies.Value.ToLookup(a => a.QuellAssetId);

        // -- Tạo một cái report ảo đặt root là ziel
        var mockReport = new ImpactAnalysisReportDto()
        {
            RootAssetId = request.ZielAssetId,
            AnalysisDirection = AnalysisDirection.Downstream
        };

        DfsIterativeEngineImpact(request.ZielAssetId, mockReport, assetAbhaengigkeiten, AnalysisDirection.Downstream);

        // Nếu trong đám bị ảnh hưởng từ B có chứa A -> vòng lặp
        bool createCircularDependency = mockReport.Nodes.Any(n => n.AssetId == request.QuellAssetId);
        if (createCircularDependency)
        {
            return Result<DependencyEdgeDto>.Failure(AssetAbhaengigkeitenErrors.CircularDependency);
        }

        var newDependency = new AssetAbhaengigkeit(request.QuellAssetId, request.ZielAssetId, request.Nutzungskontext,
            request.IstKritisch);
        _unitOfWork.SoftwareAssetRepository.AddDependency(newDependency);
        await _unitOfWork.SaveChangesAsync(ct);

        // -- Lấy tên Asset (Đảm bảo Datenkonsistenz) -- //
        // Truy vấn trực tiếp bằng ID để lấy tên chính xác nhất từ bảng gốc (Source of Truth)
        var quellAssetResult = await _unitOfWork.SoftwareAssetRepository.GetByIdAsync(request.QuellAssetId, ct);
        var zielAssetResult = await _unitOfWork.SoftwareAssetRepository.GetByIdAsync(request.ZielAssetId, ct);

        var quellName = quellAssetResult.IsSuccess ? quellAssetResult.Value.Bezeichnung : "Unbekannt";
        var zielName = zielAssetResult.IsSuccess ? zielAssetResult.Value.Bezeichnung : "Unbekannt";
        var createdEdgeDto = new DependencyEdgeDto()
        {
            QuellAssetId = request.QuellAssetId,
            QuellAssetName = quellName,
            ZielAssetId = request.ZielAssetId,
            ZielAssetName = zielName,
            Nutzungskontext = request.Nutzungskontext,
            IstKritisch = request.IstKritisch,
        };
        return Result<DependencyEdgeDto>.Success(createdEdgeDto);
    }

    public async Task<Result> DeleteDependencyAsync(Guid quellId, Guid zielId, CancellationToken ct)
    {
        var dependencyResult = await _unitOfWork.SoftwareAssetRepository.GetDependencyAsync(quellId, zielId, ct);
        if (!dependencyResult.IsSuccess)
        {
            return Result.Failure(dependencyResult.ErrorInfo);
        }

        var dependency = dependencyResult.Value;
        _unitOfWork.SoftwareAssetRepository.RemoveDependency(dependency);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<ArchitecturalAuditReportDto>> AuditArchitecturalLoopsAsync(CancellationToken ct)
    {
        // -- Kéo dữ liệu lên Ram -- //
        var allAssetsResult = await _unitOfWork.SoftwareAssetRepository.GetAllAsync(ct);
        var allDepsResult = await _unitOfWork.SoftwareAssetRepository.GetAllDependencyGraphDataAsync(ct);

        if (!allAssetsResult.IsSuccess || !allDepsResult.IsSuccess)
        {
            return Result<ArchitecturalAuditReportDto>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
        }

        var allAssets = allAssetsResult.Value;
        var assetLookup = allDepsResult.Value.ToLookup(d => d.QuellAssetId);
        var assetDic = allAssets.ToDictionary(a => a.Id);

        var report = new ArchitecturalAuditReportDto { TotalNodesScanned = allAssets.Count() };
        // -- Khởi tạo các biến tòoàn cục dùng để lưu vết -- //
        var globalFinished = new HashSet<Guid>();
        var detectedCycleHashes = new HashSet<string>();
        // --- BƯỚC 3: Duyệt qua từng Asset trong hệ thống ---
        foreach (var asset in allAssets)
        {
            // Nếu đã quét xong 100% ở vòng lặp trước thì bỏ qua
            if (globalFinished.Contains(asset.Id)) continue;

            // Khởi tạo đồ nghề cho thuật toán DFS
            var stack = new Stack<(Guid NodeId, bool IsFinishing)>();
            var inProzess = new HashSet<Guid>();
            var activePath = new List<Guid>();
            stack.Push((asset.Id, false));

            // --- BƯỚC 4: Bắt đầu vòng lặp duyệt đồ thị ---
            while (stack.Count > 0)
            {
                var current = stack.Pop();
                var currentId = current.NodeId;

                // XỬ LÝ RÚT QUÂN: Đã đi hết các nhánh con của Node này
                if (current.IsFinishing)
                {
                    inProzess.Remove(currentId);
                    globalFinished.Add(currentId);
                    activePath.RemoveAt(activePath.Count - 1);
                    continue;
                }

                // Nếu gặp một Node an toàn đã được duyệt từ nhánh khác (Diamond)
                if (globalFinished.Contains(currentId)) continue;

                // ĐÁNH DẤU TIẾN QUÂN
                inProzess.Add(currentId);
                activePath.Add(currentId);
                // Đẩy lại chính nó vào Stack nhưng đánh dấu cờ IsFinishing = true để xử lý rút quân sau này
                stack.Push((currentId, true));
                foreach (var edge in assetLookup[currentId])
                {
                    var zielNodeId = edge.ZielAssetId;

                    // NẾU BẮT ĐƯỢC VÒNG LẶP RỒI NÈ
                    if (inProzess.Contains(zielNodeId))
                    {
                        // Cắt lấy đoạn bị lặp từ cuốn sổ activePath
                        var cycleStartIndex = activePath.IndexOf(zielNodeId);
                        var cycleIds = activePath.Skip(cycleStartIndex).ToList();

                        // Tạo mã định danh chống trùng (A->B->C giống B->C->A)
                        var orderedCycleForHash = cycleIds.OrderBy(id => id).Select(id => id.ToString());
                        var cycleHashKey = string.Join("|", orderedCycleForHash);

                        // Nếu vòng lặp chưa từng xuất hiện
                        if (detectedCycleHashes.Add(cycleHashKey))
                        {
                            // Dùng assetDic để lấy tên cực nhanh
                            var pathNames = cycleIds.Select(id => assetDic[id].Bezeichnung);
                            var cyclePathStr = string.Join(" -> ", pathNames) +
                                               $" -> {assetDic[zielNodeId].Bezeichnung}";

                            var edges = new List<DependencyEdgeDto>();

                            for (int i = 0; i < cycleIds.Count; i++)
                            {
                                var quellId = cycleIds[i];
                                var zielId = cycleIds[(i + 1) % cycleIds.Count];

                                // Lấy object từ assetDic thay vì xài FirstOrDefault(allAssets)
                                var quellAsset = assetDic[quellId];
                                var zielAsset = assetDic[zielId];
                                var dependencyEntity =
                                    assetLookup[quellId].FirstOrDefault(d => d.ZielAssetId == zielId);

                                if (dependencyEntity != null)
                                {
                                    edges.Add(new DependencyEdgeDto
                                    {
                                        QuellAssetId = quellId,
                                        QuellAssetName = quellAsset.Bezeichnung,
                                        ZielAssetId = zielId,
                                        ZielAssetName = zielAsset.Bezeichnung,
                                        Nutzungskontext = dependencyEntity.Nutzungskontext ?? string.Empty,
                                        IstKritisch = dependencyEntity.IstKritisch
                                    });
                                }
                            }

                            report.DetectedCycles.Add(new CycleDetailsDto
                            {
                                CyclePath = cyclePathStr,
                                Edges = edges,
                                HighestKritikalitaet = cycleIds
                                    .Select(id => assetDic[id].Kritikalitaet.ToString())
                                    .OrderByDescending(k =>
                                        k == "Kritisch" ? 4 : k == "Hoch" ? 3 : k == "Mittel" ? 2 : 1)
                                    .FirstOrDefault() ?? "Gering"
                            });
                        }

                        continue; // Ghi chép vòng lặp xong thì bỏ qua, không Push vô Stack
                    }

                    // Nếu gặp thằng con đã an toàn (Diamond) thì bỏ qua
                    if (globalFinished.Contains(zielNodeId)) continue;

                    // Nếu thằng con sạch sẽ 100% -> Cho đứng xếp hàng vô Stack
                    stack.Push((zielNodeId, false));
                }
            }
        }

        report.TotalCyclesFound = report.DetectedCycles.Count;
        foreach (var cycleDetailsDto in report.DetectedCycles)
        {
            cycleDetailsDto.MermaidMarkup = MermaidGenerator.GenerateCycleGraph(cycleDetailsDto);
        }

        return Result<ArchitecturalAuditReportDto>.Success(report);
    }

    public async Task<Result<List<CriticalHubDto>>> GetCriticalHubsAsync(int topN, CancellationToken ct)
    {
        // -- Kéo hết dữ liệu từ ram -- //
        var allAssetsResult = await _unitOfWork.SoftwareAssetRepository.GetAllAsync(ct);
        var allDependenciesResult = await _unitOfWork.SoftwareAssetRepository.GetAllDependencyGraphDataAsync(ct);
        if (!allDependenciesResult.IsSuccess || !allAssetsResult.IsSuccess)
        {
            return Result<List<CriticalHubDto>>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
        }

        var allAssets = allAssetsResult.Value;
        var assetDic = allAssets.ToDictionary(a => a.Id);
        // -- Tìm theo hướng upstream -- //
        var allDependencies = allDependenciesResult.Value.ToLookup(d => d.ZielAssetId);
        long totalGlobalUsers = allAssets.Sum(a => a.BetroffeneNutzerZahl);
        var hubScores = new List<CriticalHubDto>();
        // -- Chạy DFS đo lường rủi ro cho từng Asset -- //
        foreach (var asset in allAssets)
        {
            var stack = new Stack<Guid>();
            var impactedSystemIds = new HashSet<Guid>();
            long totalUsersAtRisk = 0;

            stack.Push(asset.Id);
            impactedSystemIds.Add(asset.Id);
            while (stack.Count > 0)
            {
                var currentId = stack.Pop();
                if (assetDic.TryGetValue(currentId, out var currentAsset))
                {
                    totalUsersAtRisk += currentAsset.BetroffeneNutzerZahl;
                }

                // -- Tìm những thằng cấp trên đang phụ thuộc vào curentId này
                var impactedEdges = allDependencies[currentId];
                foreach (var edge in impactedEdges)
                {
                    var parentId = edge.QuellAssetId;
                    if (impactedSystemIds.Add(parentId))
                    {
                        stack.Push(parentId);
                    }
                }
            }

            // -- Tính ảnh hưởng toàn cục -- //
            double globalImpactPercent = totalGlobalUsers > 0
                ? Math.Round((double)totalUsersAtRisk / totalGlobalUsers * 100, 2)
                : 0;
            hubScores.Add(new CriticalHubDto()
            {
                AssetId = asset.Id,
                AssetName = asset.Bezeichnung,
                Type = asset.Typ.ToString(),
                Kritikalitaet = asset.Kritikalitaet.ToString(),
                DirectUsers = asset.BetroffeneNutzerZahl,
                BlastRadiusUsers = totalUsersAtRisk,
                ImpactSystemCount = impactedSystemIds.Count - 1, // Trừ chính nó ra
                GlobalImpactPercent = globalImpactPercent
            });
        }

        // -- BƯỚC 4: Sắp xếp để tìm ra những "Trùm Cuối" nguy hiểm nhất -- //
        var topRisks = hubScores
            .OrderByDescending(h => h.BlastRadiusUsers) // Ưu tiên 1: Thằng nào làm chết nhiều user nhất lên đầu
            .ThenByDescending(h => h.ImpactSystemCount) // Ưu tiên 2: Thằng nào kéo sập nhiều app nhất
            .ThenByDescending(h =>
                h.Kritikalitaet == "Kritisch" ? 4 :
                h.Kritikalitaet == "Hoch" ? 3 :
                h.Kritikalitaet == "Mittel" ? 2 : 1) // Ưu tiên 3: Độ nghiêm trọng nội tại
            .Take(topN) // Chỉ lấy top N thằng theo yêu cầu của API
            .ToList();
        return Result<List<CriticalHubDto>>.Success(topRisks);
    }

    private void DfsIterativeEngineImpact(Guid quellId, ImpactAnalysisReportDto report,
        ILookup<Guid, AssetAbhaengigkeit> assetAbhaengigkeiten, AnalysisDirection direction)
    {
        // -- Iterative DFS: Dùng Stack chứa [Id của root, độ sâu hiện tại]
        var stack = new Stack<(Guid NodeId, int Depth, bool IsFinishing)>();
        var addedNodes = new HashSet<Guid>();
        var addedEdges = new HashSet<(Guid Quell, Guid Ziel)>();

        // -- Hai cái túi quan trọng cho circular và diamond -- //
        var inProzess = new HashSet<Guid>();
        var inFinished = new HashSet<Guid>();
        // -- Đánh dấu thằng gốc đã biết r -- //
        addedNodes.Add(quellId);
        // -- Bỏ thằng Root vô Stack với Depth = 1 -- //
        stack.Push((quellId, 1, false));
        while (stack.Count > 0)
        {
            // -- lấy thằng trên cùng ra xử lý -- //
            var current = stack.Pop();
            var currentId = current.NodeId;
            var currentDepth = current.Depth;
            var isFinishing = current.IsFinishing;
            if (isFinishing)
            {
                inProzess.Remove(currentId); // Đã đi hết các nhánh con, gỡ ra khỏi diện nghi vấn
                inFinished.Add(currentId); // Đánh dấu xong xuôi
                continue;
            }

            // --- ĐÂY LÀ CHỖ BẮT VÒNG LẶP XỊN --- //
            if (inProzess.Contains(currentId))
            {
                report.HasCircularDependency = true;
                continue;
            }

            // Nếu gặp lại một thằng màu đen (đã xong ở nhánh khác) -> Đây là Diamond, bỏ qua
            if (inFinished.Contains(currentId))
            {
                continue;
            }

            // -- đánh dấu đã đi qua -- //
            inProzess.Add(currentId);
            // Đẩy lại chính nó vào stack nhưng kèm flag "isFinishing = true" để xử lý sau khi xong các con
            stack.Push((currentId, currentDepth, true));
            // -- tìm các mục tiêu mà quell gọi tới -- //
            var zielEdges = assetAbhaengigkeiten[currentId];

            foreach (var edge in zielEdges)
            {
                // 1. Xác định đúng Node tiếp theo dựa theo hướng chạy
                var zielNode = direction == AnalysisDirection.Downstream ? edge.ZielAsset : edge.QuellAsset;

                // 2. CHECK VÒNG LẶP & DIAMOND TRƯỚC (Né việc xử lý thừa)
                if (inProzess.Contains(zielNode.Id))
                {
                    report.HasCircularDependency = true;
                    continue; // Gặp vòng lặp thì báo cáo rồi bỏ qua, không Push vô Stack
                }

                if (inFinished.Contains(zielNode.Id))
                {
                    continue; // Gặp Diamond thì bỏ qua luôn
                }

                // 3. LOG BÁO CÁO (Chỉ log khi Node thực sự hợp lệ và đi tiếp được)
                if (!addedNodes.Contains(zielNode.Id))
                {
                    report.Nodes.Add(new ImpactedNodeDto()
                    {
                        AssetId = zielNode.Id,
                        AssetName = zielNode.Bezeichnung,
                        BetroffeneNutzerZahl = zielNode.BetroffeneNutzerZahl,
                        DepthLevel = currentDepth, // Lấy độ sâu hiện tại để log
                        Kritikalitaet = zielNode.Kritikalitaet.ToString(),
                        Kundensegment = zielNode.Kundensegment,
                        Status = zielNode.Status.ToString(),
                        SystemGruppe = zielNode.SystemGruppe,
                        Type = zielNode.Typ.ToString(),
                        Verantwortlicher = zielNode.Verantwortlicher,
                        VerantwortlicherEmail = zielNode.VerantwortlicherEmail,
                    });

                    addedNodes.Add(zielNode.Id);
                }

                // Log mũi tên (Edge) kết nối giữa 2 Node
                var edgeKey = (edge.QuellAssetId, edge.ZielAssetId);
                if (!addedEdges.Contains(edgeKey))
                {
                    report.Edges.Add(new DependencyEdgeDto()
                    {
                        QuellAssetId = edge.QuellAssetId,
                        QuellAssetName = edge.QuellAsset.Bezeichnung,
                        ZielAssetId = edge.ZielAssetId,
                        ZielAssetName = edge.ZielAsset.Bezeichnung,
                    });
                    addedEdges.Add(edgeKey);
                }

                // 4. PUSH VÀO STACK AN TOÀN
                stack.Push((zielNode.Id, currentDepth + 1, false));
            }
        }
    }
}