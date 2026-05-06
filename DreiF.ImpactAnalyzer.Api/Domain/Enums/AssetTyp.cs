namespace DreiF.ImpactAnalyzer.Api.Domain.Enums;

/// <summary>
/// Technologische Klassifizierung der Software-Komponenten im System-Graph.
/// </summary>
public enum AssetTyp
{
    /// <summary> Frontend-Anwendung (WebTop). </summary>
    Web = 1,

    /// <summary> Schnittstelle für Datenaustausch (REST, SOAP). </summary>
    API = 2,

    /// <summary> Programmbibliothek oder Shared Component. </summary>
    DLL = 3,

    /// <summary> Persistenzschicht (SQL, NoSQL Datenbanken). </summary>
    DB = 4,

    /// <summary> Automatisierungsskript (PowerShell, Bash). </summary>
    Script = 5,

    /// <summary> Geplante Hintergrundverarbeitung. </summary>
    BatchLauf = 6,
    Infrastructure = 7 // Thêm cái này để chứa AD, Firewall, Load Balancer...
}