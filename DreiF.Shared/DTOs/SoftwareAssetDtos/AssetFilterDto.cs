using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;

public record AssetFilterDto(
    string? Bezeichnung,
    AssetTyp? Typ,
    AssetStatus? Status,
    AssetKritikalitaet? Kritikalitaet,
    string? SystemGruppe,
    string? VerantwortlicherEmail,
    DateTime? AuditBeforeDate,
    int? MinBetroffeneNutzer
);