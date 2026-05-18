using DreiF.ImpactAnalyzer.Api.Application.DTOs.KritikalitaetDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;
using DreiF.ImpactAnalyzer.Api.Application.Enums;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Responses;
using DreiF.ImpactAnalyzer.Api.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace DreiF.ImpactAnalyzer.Api.Controllers;

[ApiController]
[Route("api/v1/analysis")]
public class AnalysisController : ApiController
{
    private readonly ISoftwareAssetService _softwareAssetService;

    public AnalysisController(ISoftwareAssetService softwareAssetService)
    {
        _softwareAssetService = softwareAssetService;
    }
    /// <summary>
    /// Führt eine Auswirkungsanalyse (Impact Analysis) für ein bestimmtes Software-Asset durch.
    /// </summary>
    /// <remarks>
    /// Diese Schnittstelle analysiert die Abhängigkeiten eines Assets mithilfe einer optimierten 
    /// Graph-Engine (Iteratives DFS). Sie berechnet das finanzielle/operative Risiko (Blast Radius) 
    /// und generiert direkt ein passendes Mermaid.js-Markup für die visuelle Darstellung im Frontend.
    /// 
    /// **Hinweis zu den Standardwerten:**
    /// Wenn keine Parameter für `direction` und `strategy` übergeben werden, wird die Analyse 
    /// standardmäßig abwärts gerichtet (**Downstream**) ausgeführt und nach dem **Blast Radius** gruppiert.
    /// </remarks>
    /// <param name="id">Die eindeutige GUID des Root-Assets (das Epizentrum der Analyse).</param>
    /// <param name="direction">Die Analyserichtung: 'Downstream' (welche Assets hängen von mir ab) oder 'Upstream' (von welchen Assets hänge ich ab).</param>
    /// <param name="strategy">Die Gruppierungsstrategie für das Mermaid-Diagramm (z. B. nach Blast Radius, Systemgruppe oder Kritikalität).</param>
    /// <param name="ct">Das Token zum Abbrechen der asynchronen Operation (CancellationToken).</param>
    /// <returns>Ein detaillierter Analysebericht (Report) inklusive des berechneten Risikos und des Mermaid-Markups.</returns>
    /// <response code="200">Die Analyse wurde erfolgreich durchgeführt. Gibt den vollständigen Bericht zurück.</response>
    /// <response code="400">Die Anfrage ist ungültig (z. B. leere Asset-ID) oder die Systemdaten für den Graph sind aktuell nicht verfügbar.</response>
    /// <response code="404">Das angeforderte Root-Asset wurde im System nicht gefunden.</response>
    /// <response code="503">Die Systemdaten für den Abhängigkeitsgraph sind aktuell nicht verfügbar (Datenbank- oder Infrastrukturfehler).</response>
    [ProducesResponseType(typeof(ImpactAnalysisReportDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)] 
    [HttpGet("impact/{id:guid}")]
    public async Task<IActionResult> GetImpactAnalysisAsync(
        [FromRoute] Guid id,
        [FromQuery] AnalysisDirection direction = AnalysisDirection.Downstream,
        [FromQuery] GraphViewStrategy strategy = GraphViewStrategy.ByBlastRadius,
        CancellationToken ct = default)
    {
        // Nhờ 2 cái default value ở Query, Frontend gọi /impact/{id} không thôi 
        // nó sẽ tự hiểu là lấy Downstream + gom nhóm theo Bán kính (Blast Radius).
        var result = await _softwareAssetService.ImpactAnalysisAsync(id, direction, strategy, ct);

        // Gọi hàm của Base Controller -> Tự trả về 200 OK + vỏ bọc ApiResponse
        return HandleResult(result);
    }
    /// <summary>
    /// Führt einen systemweiten Radar-Scan durch, um architektonische Schleifen (Circular Dependencies / Technical Debt) zu finden.
    /// </summary>
    /// <remarks>
    /// Dieser Endpunkt analysiert den gesamten Abhängigkeitsgraphen der Datenbank mithilfe eines iterativen DFS-Algorithmus.
    /// Es liefert für jede gefundene Schleife die betroffenen Kanten, die höchste Kritikalität sowie das zugehörige Mermaid.js-Markup.
    /// </remarks>
    /// <param name="ct">Das Token zum Abbrechen der asynchronen Operation (CancellationToken).</param>
    /// <returns>Ein Architekturaudit-Bericht (Audit Report) mit einer Liste aller identifizierten Zyklen und deren Details.</returns>
    /// <response code="200">Der Scan wurde erfolgreich ausgeführt. Gibt den Audit-Bericht zurück (auch wenn keine Zyklen gefunden wurden).</response>
    /// <response code="503">Die Systemdaten für den Graph-Scan sind aktuell nicht verfügbar (Datenbank- oder Infrastrukturfehler).</response>
    [ProducesResponseType(typeof(ArchitecturalAuditReportDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [HttpGet("circular")]
    public async Task<IActionResult> AuditArchitecturalLoopsAsync(CancellationToken ct = default)
    {
        // Kích hoạt máy quét Rada dưới tầng Service
        var result = await _softwareAssetService.AuditArchitecturalLoopsAsync(ct);

        // Bọc vỏ ApiResponse (tự bắt lỗi 400/404/500 nếu có)
        return HandleResult(result);
    }
    
    /// <summary>
    /// Ermittelt die kritischsten Kernsysteme (Critical Hubs) mit dem größten Schadensradius (Blast Radius).
    /// </summary>
    /// <remarks>
    /// Dieser Endpunkt führt eine systemweite Risikoanalyse durch, indem er für jedes Asset den Upstream-Pfad traversiert. 
    /// Dadurch wird berechnet, wie viele Endnutzer (`BlastRadiusUsers`) und übergeordnete Systeme (`ImpactSystemCount`)
    /// bei einem potenziellen Ausfall dieses Assets direkt oder indirekt mitgerissen würden.
    /// 
    /// Die Sortierung der Top-Risiken erfolgt priorisiert nach:
    /// 1. Höchste Anzahl gefährdeter Nutzer insgesamt.
    /// 2. Höchste Anzahl betroffener Teilsysteme.
    /// 3. Interne Kritikalitätsstufe des Assets (Kritisch > Hoch > Mittel > Gering).
    /// </remarks>
    /// <param name="topN">Die Anzahl der abzufragenden Top-Risiko-Assets (Standardwert: 10. Werte kleiner-gleich 0 werden automatisch auf 10 gesetzt).</param>
    /// <param name="ct">Das Token zum Abbrechen der asynchronen Operation (CancellationToken).</param>
    /// <returns>Eine Liste der kritischsten Infrastrukturknotenpunkte, sortiert nach ihrem globalen Risikopotenzial.</returns>
    /// <response code="200">Die Risikoanalyse wurde erfolgreich ausgeführt. Gibt die Liste der Critical Hubs zurück.</response>
    /// <response code="400">Die Anfrage ist ungültig oder fehlerhaft.</response>
    /// <response code="503">Die Systemdaten für die Risikoanalyse sind aktuell nicht verfügbar (Datenbank- oder Infrastrukturfehler).</response>
    [HttpGet("top-risks")]
    [ProducesResponseType(typeof(List<CriticalHubDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(typeof(ApiResponse<List<CriticalHubDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetTopCriticalHubsAsync([FromQuery] int topN = 10, CancellationToken ct = default)
    {
        // Đảm bảo không ai truyền số âm vô phá hệ thống
        var safeTopN = topN > 0 ? topN : 10;

        // Kích hoạt máy quét Rada dưới tầng Service
        var result = await _softwareAssetService.GetCriticalHubsAsync(safeTopN, ct);

        // Bọc vỏ ApiResponse (tự bắt lỗi 400/404/500 nếu có)
        return HandleResult(result);
    }
}