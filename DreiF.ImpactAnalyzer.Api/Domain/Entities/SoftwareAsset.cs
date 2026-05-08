using Azure.Core;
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
    // public string ChangeReason { get; private set; } = string.Empty;

    // -- Constructor EF Core -- //
    public SoftwareAsset()
    {
    }

    // -- Constructor -- //
    public SoftwareAsset(string bezeichnung, AssetTyp typ, AssetStatus status, AssetKritikalitaet kritikalitaet,
        string technischerPfad, string verantwortlicher, string verantwortlicherEmail)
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

    public SoftwareAsset(string bezeichnung, AssetTyp typ, AssetKritikalitaet kritikalitaet, string systemGruppe,
        string technischerPfad, string verantwortlicher, string verantwortlicherEmail, int betroffeneNutzerZahl,
        string kundensegment)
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

    public void SetAusgehendeAbhaengigkeiten(List<AssetAbhaengigkeit> dependencies)
    {
        AusgehendeAbhaengigkeiten =  dependencies;
    }

    // -- Update Metadata Details -- //
    public void UpdateMetaDataDetails(string bezeichnung, AssetTyp typ, AssetStatus status,
        AssetKritikalitaet kritikalitaet,  string systemGruppe, string technischerPfad, string verantwortlicher,
        string verantwortlicherEmail,  int betroffeneNutzerZahl, string kundensegment)
    {
        // Cầu chì 1: Không bao giờ được để tên trống
        if (string.IsNullOrWhiteSpace(bezeichnung))
            throw new ArgumentException("Bezeichnung không được để trống ở tầng Domain.");

        // Cầu chì 2: Email phải có định dạng cơ bản (last line of defense)
        if (!verantwortlicherEmail.Contains("@"))
            throw new ArgumentException("Email hổng hợp lệ rồi ông ơi.");

        // Cầu chì 3: Logic nghiệp vụ đặc thù
        if (kritikalitaet == AssetKritikalitaet.Kritisch && betroffeneNutzerZahl < 0)
            throw new ArgumentException("Asset quan trọng mà số người ảnh hưởng âm là vô lý.");
        Bezeichnung = bezeichnung;
        Typ = typ;
        Status = status;
        Kritikalitaet = kritikalitaet;
        SystemGruppe = systemGruppe;
        TechnischerPfad = technischerPfad;
        Verantwortlicher = verantwortlicher;
        VerantwortlicherEmail = verantwortlicherEmail;
        BetroffeneNutzerZahl = betroffeneNutzerZahl;
        Kundensegment = kundensegment;
    }
}