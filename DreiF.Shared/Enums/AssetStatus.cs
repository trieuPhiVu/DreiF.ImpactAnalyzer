namespace DreiF.ImpactAnalyzer.Api.Domain.Enums;

/// <summary>
/// Status für die Lebenszyklus-Verwaltung und Impact-Analyse.
/// </summary>
public enum AssetStatus
{
    /// <summary> In Produktion; fließt in die Risikoberechnung ein. </summary>
    Aktiv = 1,

    /// <summary> Deaktiviert; wird bei Analysen ignoriert (Audit-Zweck). </summary>
    InAktiv = 2,

    /// <summary> In Planung; Basis für What-If-Simulationen. </summary>
    Geplant = 3,

    /// <summary> Wartungsmodus; weist auf geplante Downtime hin. </summary>
    InWartung = 4
}