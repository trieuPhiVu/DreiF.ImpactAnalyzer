using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DreiF.ImpactAnalyzer.Api.Controllers;
[ApiController]
[Route("api/v1/dependencies")]
public class DependenciesController : ApiController
{
    private readonly ISoftwareAssetService _service;

    public DependenciesController(ISoftwareAssetService service)
    {
        _service = service;
    }
    /// <summary>
    /// Erstellt eine neue Abhängigkeit (Dependency) zwischen zwei Software-Assets mit integrierter Zyklenerkennung.
    /// </summary>
    /// <remarks>
    /// Vor dem Speichern führt das System zwei essenzielle Validierungen durch:
    /// 1. **Eingabe-Validierung**: Überprüfung der DTO-Daten über den Validator (FluentValidation).
    /// 2. **Echtzeit-Zyklenerkennung**: Es wird eine temporäre Downstream-Analyse ab dem Ziel-Asset (`ZielAssetId`) simuliert. Sollte das Quell-Asset (`QuellAssetId`) in diesem Pfad existieren, wird die Operation mit einem Fehler abgelehnt, um eine zirkuläre Schleife (Circular Dependency) zu verhindern.
    /// </remarks>
    /// <param name="dto">Die Details der zu erstellenden Abhängigkeit (Quell-ID, Ziel-ID, Kontext und Kritikalität).</param>
    /// <param name="ct">Das Token zum Abbrechen der asynchronen Operation (CancellationToken).</param>
    /// <returns>Die neu erstellte Abhängigkeit inklusive der aufgelösten Asset-Namen zur Gewährleistung der Datenkonsistenz.</returns>
    /// <response code="201">Die Abhängigkeit wurde erfolgreich erstellt und im System registriert.</response>
    /// <response code="409">Die Anfrage ist ungültig (Validierungsfehler) oder es wurde eine zirkuläre Abhängigkeit entdeckt.</response>
    /// <response code="503">Die Systemdaten für die Zyklus-Validierung sind aktuell nicht verfügbar.</response>
    [HttpPost]
    [ProducesResponseType(typeof(DependencyEdgeDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [HttpPost]
    public async Task<IActionResult> CreateDependenciesAsync([FromBody] CreateDependencyRequest dto,
        CancellationToken ct)
    {
        var edgeResult = await _service.CreateDependencyAsync(dto, ct);

        return HandleCreatedResult(edgeResult);
    }

    /// <summary>
    /// Löscht eine bestehende Abhängigkeit zwischen zwei Software-Assets.
    /// </summary>
    /// <remarks>
    /// Diese Operation entfernt die direkte Verbindung vom Quell-Asset (`quellId`) zum Ziel-Asset (`zielId`). 
    /// Wenn keine entsprechende Verbindung in der Datenbank existiert, wird ein Fehler zurückgegeben.
    /// </remarks>
    /// <param name="quellId">Die GUID des Quell-Assets (Ausgangspunkt der Verbindung).</param>
    /// <param name="zielId">Die GUID des Ziel-Assets (Endpunkt der Verbindung).</param>
    /// <param name="ct">Das Token zum Abbrechen der asynchronen Operation (CancellationToken).</param>
    /// <returns>Ein leeres Zustandsergebnis bei erfolgreicher Löschung.</returns>
    /// <response code="200">Die Abhängigkeit wurde erfolgreich gelöscht.</response>
    /// <response code="404">Es wurde keine bestehende Verbindung zwischen den angegebenen Assets gefunden.</response>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete]
    public async Task<IActionResult> DeleteDependenciesAsync(
        [FromQuery] Guid quellId,
        [FromQuery] Guid zielId,
        CancellationToken ct)
    {
        var deleteResult = await _service.DeleteDependencyAsync(quellId, zielId, ct);
        return HandleResult(deleteResult);
    }
}