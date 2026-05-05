using DreiF.ImpactAnalyzer.Api.Domain.Common;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;

namespace DreiF.ImpactAnalyzer.Api.Domain.Entities;

public class SoftwareAsset : BaseEntity
{
    public Guid Id { get; private set; }
    public string Bezeichnung { get; private set; } = string.Empty;
    public AssetTyp Typ { get; private set; }
    public AssetStatus Status { get; private set; }
    public string SystemGruppe { get; private set; } = string.Empty;
    public string TechnischerPfad { get; private set; } = string.Empty;

    public string Verantwortlicher { get; private set; } = string.Empty;

    // -- Navigation properties -- //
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
    public SoftwareAsset(string bezeichnung, AssetTyp typ)
    {
        Id = Guid.NewGuid();
        Bezeichnung = bezeichnung;
        Typ = typ;
    }
}