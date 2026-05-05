using DreiF.ImpactAnalyzer.Api.Domain.Common;

namespace DreiF.ImpactAnalyzer.Api.Domain.Entities;

public class AssetAbhaengigkeit : BaseEntity
{
    public Guid QuellAssetId { get; private set; } // Thằng đi gọi (A)
    public SoftwareAsset QuellAsset { get; private set; } = null!;

    public Guid ZielAssetId { get; private set; }
    public SoftwareAsset ZielAsset { get; private set; } = null!;

    public string Nutzungskontext { get; private set; } = string.Empty;
    public bool IstKritisch { get; private set; } // Cờ báo động

    // -- Constructor EF Core -- //
    public AssetAbhaengigkeit()
    {
    }
    
    // -- Constructor -- //
    public AssetAbhaengigkeit(Guid quellAssetId, Guid zielAssetId, string nutzungskontext, bool istKritisch)
    {
        QuellAssetId = quellAssetId;
        ZielAssetId = zielAssetId;
        Nutzungskontext = nutzungskontext;
        IstKritisch = istKritisch;
    }
}