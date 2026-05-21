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
using DreiF.Shared.Results;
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

    /// <summary>
    /// Führt eine Auswirkungsanalyse (Impact-Analyse) für ein bestimmtes Software-Asset durch.
    /// Ermittelt ausgehend vom angegebenen Quell-Asset (Epizentrum) alle betroffenen oder beeinflussenden Abhängigkeiten.
    /// </summary>
    /// <param name="quellAssetId">Die eindeutige ID des Quell-Assets, das als Ausgangspunkt (Epizentrum) der Analyse dient.</param>
    /// <param name="direction">Die Analyserichtung (Upstream oder Downstream) zur Ermittlung der Abhängigkeitskette.</param>
    /// <param name="strategy">Die Strategie zur Darstellung und Generierung des Graph-Layouts (Mermaid-Markup).</param>
    /// <param name="cancellationToken">Das Token zur Überwachung und Signalisierung einer Beendigungsanforderung für den asynchronen Vorgang.</param>
    public async Task<Result<ImpactAnalysisReportDto>> ImpactAnalysisAsync(Guid quellAssetId,
        AnalysisDirection direction,
        GraphViewStrategy strategy,
        CancellationToken cancellationToken)
    {
        if (quellAssetId == Guid.Empty)
        {
            return Result<ImpactAnalysisReportDto>.Failure(AssetErrors.InvalidId);
        }

        // -- Das Quell-Asset (Epizentrum) ermitteln -- //
        var assetResult = await _unitOfWork.SoftwareAssetRepository.GetByIdAsync(quellAssetId, cancellationToken);
        if (!assetResult.IsSuccess)
        {
            return Result<ImpactAnalysisReportDto>.Failure(AssetErrors.NotFound);
        }

        var rootAsset = assetResult.Value;
        // -- Alle Abhängigkeiten in den Arbeitsspeicher (RAM) laden, um sie zu verarbeiten -- //
        var allDependencies =
            await _unitOfWork.SoftwareAssetRepository.GetAllDependencyGraphDataAsync(cancellationToken);
        if (!allDependencies.IsSuccess)
        {
            return Result<ImpactAnalysisReportDto>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
        }

        // -- Erstellt ein Lookup über den Schlüssel, um je nach Analyserichtung (Direction) die betroffenen oder beeinflussenden Assets zu gruppieren -- //
        ILookup<Guid, AssetAbhaengigkeit> assetAbhaengigkeiten;
        if (direction == AnalysisDirection.Downstream)
        {
            assetAbhaengigkeiten = allDependencies.Value.ToLookup(a => a.ZielAssetId);
        }
        else
        {
            assetAbhaengigkeiten = allDependencies.Value.ToLookup(a => a.QuellAssetId);
        }

        // -- ReportDto initialisieren -- //
        var report = new ImpactAnalysisReportDto()
        {
            RootAssetId = quellAssetId,
            AnalysisDirection = direction,
        };
        
        // -- Das Epizentrum vor dem rekursiven Aufruf hinzufügen -- //
        // // -- Da die Rekursion nur die nachfolgenden Knoten (Kinder) beinhaltet -- //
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
        // -- Rekursive Funktion aufrufen: RunDfs(rootId, currentDepth, visited, report) -- //
        DfsIterativeEngineImpact(quellAssetId, report, assetAbhaengigkeiten, direction);

        // -- Risiko berechnen -- //
        report.UpdateSummary();

        // -- Mermaid-Diagramm generieren -- //
        report.MermaidMarkup = MermaidGenerator.GenerateGraph(report, strategy);
        // -- Result.Success(report) zurückgeben -- //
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

        DfsIterativeEngineImpact(request.ZielAssetId, mockReport, assetAbhaengigkeiten, AnalysisDirection.Upstream);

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
    
    /// <summary>
    /// Führt ein architektonisches Audit durch, um zyklische Abhängigkeiten (Kreisbezüge) zwischen Software-Assets zu identifizieren.
    /// </summary>
    /// <remarks>
    /// Die Analyse basiert auf einer iterativen Tiefensuche (DFS-Forest-Ansatz), um einen StackOverflow bei tiefen Graphen zu verhindern.
    /// Erkannte Zyklen werden anhand der beteiligten Asset-IDs normalisiert, sodass Rotationen desselben Kreisbezugs (z. B. A->B->C vs. B->C->A) 
    /// als Duplikate erkannt und nicht mehrfach im Bericht aufgeführt werden.
    /// </remarks>
    /// <param name="ct">Das Token zur Überwachung und Signalisierung einer Beendigungsanforderung für den asynchronen Vorgang.</param>
    /// <returns>
    /// Ein <see cref="Result{T}"/> mit dem Typ <see cref="ArchitecturalAuditReportDto"/>, das die Gesamtanzahl der gescannten Knoten 
    /// sowie detaillierte Informationen zu allen eindeutigen erkannten Zyklen (inklusive Pfadhistorie, betroffenen Kanten und maximaler Kritikalität) enthält.
    /// </returns>
    public async Task<Result<ArchitecturalAuditReportDto>> AuditArchitecturalLoopsAsync(CancellationToken ct)
    {
        // -- Lädt alle Assets und Abhängigkeiten in den Arbeitsspeicher (RAM) -- //
        var allAssetsResult = await _unitOfWork.SoftwareAssetRepository.GetAllAsync(ct);
        var allDepsResult = await _unitOfWork.SoftwareAssetRepository.GetAllDependencyGraphDataAsync(ct);

        if (!allAssetsResult.IsSuccess || !allDepsResult.IsSuccess)
        {
            return Result<ArchitecturalAuditReportDto>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
        }

        var allAssets = allAssetsResult.Value;
        
        // -- Erstellt ein Lookup für ausgehende Abhängigkeiten -- //
        var assetLookup = allDepsResult.Value.ToLookup(d => d.QuellAssetId);
        var assetDic = allAssets.ToDictionary(a => a.Id);

        var report = new ArchitecturalAuditReportDto { TotalNodesScanned = allAssets.Count() };
        
        // -- Globaler Status zur Vermeidung redundanter Scans und doppelter Zyklusberichte -- //
        var globalFinished = new HashSet<Guid>();
        var detectedCycleHashes = new HashSet<string>();
        
        // -- Iteration über alle Assets, um isolierte Teilgraphen abzudecken -- //
        foreach (var asset in allAssets)
        {
            // -- Überspringen, wenn das Asset bereits in einem vorherigen DFS-Lauf vollständig geprüft wurde -- //
            if (globalFinished.Contains(asset.Id)) continue;

            // -- Stack-basierte DFS zur Vermeidung von StackOverflowException bei tiefen Graphen -- //
            var stack = new Stack<(Guid NodeId, bool IsFinishing)>();
            var inProzess = new HashSet<Guid>(); // Aktuell im Rekursionspfad befindliche Knoten 
            var activePath = new List<Guid>(); // Reihenfolge der Knoten im aktuellen Pfad
            stack.Push((asset.Id, false));
            
            while (stack.Count > 0)
            {
                var current = stack.Pop();
                var currentId = current.NodeId;

                // -- BACKTRACKING-PHASE (Rückzug): Alle Kindknoten dieses Assets wurden vollständig exploriert -- //
                if (current.IsFinishing)
                {
                    inProzess.Remove(currentId);
                    globalFinished.Add(currentId);
                    activePath.RemoveAt(activePath.Count - 1);
                    continue;
                }

                // -- Vermeidung von Redundanz bei Diamond-Abhängigkeiten -- //
                if (globalFinished.Contains(currentId)) continue;

                // -- Markierung als "In Bearbeitung -- //
                inProzess.Add(currentId);
                activePath.Add(currentId);
                
                // -- Schiebt denselben Knoten mit 'IsFinishing = true' erneut auf den Stack, um das spätere Backtracking (Rückzug) zu steuern -- //
                stack.Push((currentId, true));
                foreach (var edge in assetLookup[currentId])
                {
                    var zielNodeId = edge.ZielAssetId;

                    // --- ZYKLUS ERKANNT: Kreisbezug im aktiven Pfad identifiziert --- //
                    if (inProzess.Contains(zielNodeId))
                    {
                        // -- Extrahiert den betroffenen Teilpfad aus der Historie (activePath) -- //
                        var cycleStartIndex = activePath.IndexOf(zielNodeId);
                        var cycleIds = activePath.Skip(cycleStartIndex).ToList();

                        // -- Normalisiert den Hash anhand der beteiligten Asset-IDs, damit Zyklen mit derselben Asset-Gruppe als Duplikat erkannt werden -- //
                        var orderedCycleForHash = cycleIds.OrderBy(id => id).Select(id => id.ToString());
                        var cycleHashKey = string.Join("|", orderedCycleForHash);

                        // -- Protokolliert den Zyklus nur, wenn er im aktuellen Audit-Lauf noch nicht erfasst wurde -- //
                        if (detectedCycleHashes.Add(cycleHashKey))
                        {
                            // -- Schnelle Namensauflösung über das O(1) assetDic -- //
                            var pathNames = cycleIds.Select(id => assetDic[id].Bezeichnung);
                            var cyclePathStr = string.Join(" -> ", pathNames) +
                                               $" -> {assetDic[zielNodeId].Bezeichnung}";

                            var edges = new List<DependencyEdgeDto>();
                            // Rekonstruiert die einzelnen Kanten (Edges) innerhalb des Zyklus
                            for (int i = 0; i < cycleIds.Count; i++)
                            {
                                var quellId = cycleIds[i];
                                var zielId = cycleIds[(i + 1) % cycleIds.Count];

                                // -- Holt die konkrete Entität für den Nutzungskontext aus dem lokalen Lookup -- //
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

                        continue; // Zyklus abgearbeitet, bricht die weitere Exploration dieses Pfads ab
                    }

                    // -- Überspringen, falls der Kindknoten bereits in einem anderen Ast vollständig verarbeitet wurde (Diamond) -- //
                    if (globalFinished.Contains(zielNodeId)) continue;

                    // -- Knoten ist unberührt -> Für die nächste DFS-Iteration auf den Stack legen -- //
                    stack.Push((zielNodeId, false));
                }
            }
        }

        // -- Generierung von Mermaid-Markup für die visuelle Darstellung der Audit-Ergebnisse -- //
        report.TotalCyclesFound = report.DetectedCycles.Count;
        report.TotalCyclesFound = report.DetectedCycles.Count;
        foreach (var cycleDetailsDto in report.DetectedCycles)
        {
            cycleDetailsDto.MermaidMarkup = MermaidGenerator.GenerateCycleGraph(cycleDetailsDto);
        }

        return Result<ArchitecturalAuditReportDto>.Success(report);
    }
    
    /// <summary>
    /// Identifiziert die kritischsten Knotenpunkte (Critical Hubs) im System basierend auf ihrer Downstream-Auswirkung (Blast Radius).
    /// </summary>
    /// <remarks>
    /// Für jedes Asset wird mittels einer iterativen Tiefensuche (DFS) ermittelt, welche nachgelagerten Systeme und Endbenutzer bei einem 
    /// potenziellen Ausfall dieses Assets kaskadierend mitleiden würden (Downstream Impact). Die Ergebnisse werden mehrstufig sortiert: 
    /// primär nach der Anzahl gefährdeter Benutzer (BlastRadiusUsers), sekundär nach der Anzahl betroffener Systeme (ImpactSystemCount) 
    /// und tertiär nach der inhärenten Kritikalität des Assets.
    /// </remarks>
    /// <param name="topN">Die maximale Anzahl der kritischsten Knotenpunkte, die in der Ergebnisliste zurückgegeben werden sollen.</param>
    /// <param name="ct">Das Token zur Überwachung und Signalisierung einer Beendigungsanforderung für den asynchronen Vorgang.</param>
    /// <returns>
    /// Ein <see cref="Result{T}"/>, das eine sortierte Liste der Top-N <see cref="CriticalHubDto"/>s enthält, welche die gefährlichsten 
    /// Risikofaktoren der Systemarchitektur darstellen.
    /// </returns>
    public async Task<Result<List<CriticalHubDto>>> GetCriticalHubsAsync(int topN, CancellationToken ct)
    {
        // -- Lädt alle Assets und Abhängigkeiten in den Arbeitsspeicher (RAM) -- //
        var allAssetsResult = await _unitOfWork.SoftwareAssetRepository.GetAllAsync(ct);
        var allDependenciesResult = await _unitOfWork.SoftwareAssetRepository.GetAllDependencyGraphDataAsync(ct);
        if (!allDependenciesResult.IsSuccess || !allAssetsResult.IsSuccess)
        {
            return Result<List<CriticalHubDto>>.Failure(AssetAbhaengigkeitenErrors.AnalysisDataUnavailable);
        }

        // -- Erstellt ein Dictionary für den O(1)-Schnellzugriff auf die Assets -- //
        var allAssets = allAssetsResult.Value;
        var assetDic = allAssets.ToDictionary(a => a.Id);
        
        // -- Gruppiert nach ZielAssetId, um die Downstream-Abhängigkeiten (Blast Radius / Kaskadeneffekt) zu ermitteln -- //
        var allDependencies = allDependenciesResult.Value.ToLookup(d => d.ZielAssetId);
        long totalGlobalUsers = allAssets.Sum(a => a.BetroffeneNutzerZahl);
        var hubScores = new List<CriticalHubDto>();
        
        // -- Führt eine iterative DFS (Tiefensuche) durch, um das Risiko für jedes Asset zu analysieren -- //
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

                // -- Ermittelt alle nachgelagerten Downstream-Assets (QuellAssets), die von diesem Asset funktionell abhängen -- //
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

            // -- Berechnet die globale Auswirkung in Prozent -- //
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

        // -- Identifiziert die kritischsten Knotenpunkte (Critical Hubs) durch mehrstufige Sortierung -- //
        var topRisks = hubScores
            .OrderByDescending(h => h.BlastRadiusUsers) // Prio 1: Maximale Anzahl potenziell betroffener Endbenutzer
            .ThenByDescending(h => h.ImpactSystemCount) // // Prio 2: Kaskadeneffekt auf nachgelagerte Systeme
            .ThenByDescending(h =>
                h.Kritikalitaet == "Kritisch" ? 4 :
                h.Kritikalitaet == "Hoch" ? 3 :
                h.Kritikalitaet == "Mittel" ? 2 : 1) // Prio 3: Inhärente Kritikalität des Assets
            .Take(topN) // Limitiert das Ergebnis auf die angeforderte Top-N-Anzahl
            .ToList();
        return Result<List<CriticalHubDto>>.Success(topRisks);
    }

    private void DfsIterativeEngineImpact(Guid quellId, ImpactAnalysisReportDto report,
        ILookup<Guid, AssetAbhaengigkeit> assetAbhaengigkeiten, AnalysisDirection direction)
    {
        // -- Iterative DFS: Dùng Stack chứa [Id của root, độ sâu hiện tại, và trạng thái isFinishing mô tả backtracking khi dng Stack ]
        var stack = new Stack<(Guid NodeId, int Depth, bool IsFinishing)>();
        // 2 Hash Set giúp kiểm tra Node và Edge đã từng được add vào chưa, hạn chế tránh add vô tội vạ vào Stack
        // Hash Set giúp tìm kiếm vs O(1) Time-Komplexity
        var addedNodes = new HashSet<Guid>();
        var addedEdges = new HashSet<(Guid Quell, Guid Ziel)>();

        // -- Hai cái túi quan trọng cho 2 trạng thái vòng lặp và kim cương  -- //
        var inProzess = new HashSet<Guid>();
        var inFinished = new HashSet<Guid>();
        // -- Đánh dấu thằng gốc đã biết r -- //
        addedNodes.Add(quellId);
        // -- Bỏ thằng Root vô Stack với Depth = 0 -- //
        stack.Push((quellId, 0, false));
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
                var zielNode = direction == AnalysisDirection.Downstream ? edge.QuellAsset : edge.ZielAsset;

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
                        DepthLevel = currentDepth + 1, // Lấy độ sâu hiện tại để log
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

                // 4. PUSH VÀO STACK AN TOÀN
                stack.Push((zielNode.Id, currentDepth + 1, false));
            }
        }
    }
}