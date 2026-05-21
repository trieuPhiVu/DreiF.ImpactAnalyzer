using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;

public record UpdateSoftwareAssetRequest(
    Guid Id,
    string Bezeichnung,
    AssetTyp Typ,
    AssetStatus Status,
    AssetKritikalitaet Kritikalitaet,
    string SystemGruppe,
    string TechnischerPfad,
    string Verantwortlicher,
    string VerantwortlicherEmail,
    int BetroffeneNutzerZahl,
    string Kundensegment,
    string ChangeReason,
    List<Guid> DependencyIds);
    