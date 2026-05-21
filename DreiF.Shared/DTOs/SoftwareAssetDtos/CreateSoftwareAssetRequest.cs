using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;

public record CreateSoftwareAssetRequest(
    string Bezeichnung,
    AssetTyp Typ,
    AssetKritikalitaet Kritikalitaet,
    string SystemGruppe,
    string TechnischerPfad,
    string Verantwortlicher,
    string VerantwortlicherEmail,
    int BetroffeneNutzerZahl,
    string Kundensegment,
    List<Guid>? InitialDependencyIds = null);