using DreiF.ImpactAnalyzer.Api.Domain.Common;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.ImpactAnalyzer.Api.Domain.Entities;

public class SoftwareAsset : BaseEntity
{
    public Guid Id { get; init; }
    public string Bezeichnung { get; private set; } = string.Empty;
    public AssetTyp Typ { get; private set; }
    public AssetStatus Status { get; private set; }
    public AssetKritikalitaet Kritikalitaet { get; private set; }
    public string SystemGruppe { get; private set; } = string.Empty;

    public string TechnischerPfad { get; private set; } = string.Empty;

    // -- Quản lý & liên hệ -- //
    public string Verantwortlicher { get; private set; } = string.Empty;
    public string VerantwortlicherEmail { get; private set; } = string.Empty;
    // -- Audit & Dokumentation -- //
    public DateTime? LastAuditDate { get; private set; }
    public string DokumentationsLink { get; private set; } = string.Empty;
    // -- Navigation properties (Graph Edges) -- //
    public virtual ICollection<AssetAbhaengigkeit> AusgehendeAbhaengigkeiten { get; private set; } =
        new List<AssetAbhaengigkeit>();

    public virtual ICollection<AssetAbhaengigkeit> EingehendeAbhaengigkeiten { get; private set; } =
        new List<AssetAbhaengigkeit>();

    // -- Business Impact -- //
    public int BetroffeneNutzerZahl { get; private set; }
    public string Kundensegment { get; private set; } = string.Empty;

    // -- Constructor EF Core -- //
    public SoftwareAsset()
    {
    }

    // -- Constructor -- //
    public SoftwareAsset(string bezeichnung, AssetTyp typ, AssetStatus status, AssetKritikalitaet kritikalitaet, string technischerPfad, string verantwortlicher, string verantwortlicherEmail)
    {
        Id = Guid.NewGuid();
        Bezeichnung = bezeichnung;
        Typ = typ;
        Status = status;
        Kritikalitaet = kritikalitaet;
        TechnischerPfad = technischerPfad;
        Verantwortlicher = verantwortlicher;
        VerantwortlicherEmail = verantwortlicherEmail;
    }
    public SoftwareAsset(string bezeichnung, AssetTyp typ, AssetKritikalitaet kritikalitaet,string systemGruppe, string technischerPfad, string verantwortlicher, string verantwortlicherEmail, int betroffeneNutzerZahl, string kundensegment)
    {
        Id = Guid.NewGuid();
        Bezeichnung = bezeichnung;
        Typ = typ;
        Status = AssetStatus.Aktiv;
        Kritikalitaet = kritikalitaet;
        SystemGruppe = systemGruppe;
        TechnischerPfad = technischerPfad;
        Verantwortlicher = verantwortlicher;
        VerantwortlicherEmail = verantwortlicherEmail;
        BetroffeneNutzerZahl = betroffeneNutzerZahl;
        Kundensegment = kundensegment;
    }
    // -- Behaviors -- //
    public void PerformAudit()
    {
        LastAuditDate = DateTime.UtcNow;
    }
}