using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.ImpactAnalyzer.Api.Domain.Common;

public record AssetFilterCriteria(
    string? Bezeichnung,
    AssetTyp? Typ,
    AssetStatus? Status,
    AssetKritikalitaet? Kritikalitaet,
    string? SystemGruppe,
    string? VerantwortlicherEmail,
    DateTime? AuditBeforeDate,
    int? MinBetroffeneNutzer
);