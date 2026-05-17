using DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;
using DreiF.ImpactAnalyzer.Api.Application.DTOs.SoftwareAssetDtos;
using DreiF.ImpactAnalyzer.Api.Application.Interfaces;
using DreiF.ImpactAnalyzer.Api.Application.Responses;
using DreiF.ImpactAnalyzer.Api.Domain.Common.Errors;
using Microsoft.AspNetCore.Mvc;

namespace DreiF.ImpactAnalyzer.Api.Controllers;

[ApiController]
[Route("api/v1/software-assets")]
public class SoftwareAssetsController : ApiController
{
    private readonly ISoftwareAssetService _service;

    public SoftwareAssetsController(ISoftwareAssetService service)
    {
        _service = service;
    }
    /// <summary>
    /// Ruft die detaillierten Informationen eines spezifischen Software-Assets ab.
    /// </summary>
    /// <remarks>
    /// Gibt alle Metadaten des Assets zurück. Wird häufig im Anschluss an einen `Create`-Aufruf (HTTP 201) verwendet, 
    /// um die erfolgreich gespeicherten Daten zu verifizieren.
    /// </remarks>
    /// <param name="id">Die eindeutige GUID des abzufragenden Assets.</param>
    /// <returns>Ein DTO mit den vollständigen Details des angeforderten Assets.</returns>
    /// <response code="200">Das Asset wurde gefunden und erfolgreich zurückgegeben.</response>
    /// <response code="404">Das angeforderte Asset existiert nicht im System.</response>
    [ProducesResponseType(typeof(SoftwareAssetDetailDto), StatusCodes.Status200OK)] 
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAssetDetailsByIdAsync(Guid id)
    {
        var assetResponseDto = await _service.GetAssetDetailsByIdAsync(id);
        return HandleResult(assetResponseDto);
    }

    /// <summary>
    /// Ruft eine Liste aller Software-Assets ab, basierend auf den übergebenen Filterkriterien.
    /// </summary>
    /// <remarks>
    /// Diese Schnittstelle unterstützt flexible Such- und Filteroperationen (z. B. nach Typ, Status oder Kritikalität).
    /// Wenn keine Filterparameter übergeben werden, wird standardmäßig die gesamte Liste zurückgegeben.
    /// </remarks>
    /// <param name="filter">Ein Objekt, das verschiedene Filterkriterien (z. B. Suchbegriffe, Typen) kapselt.</param>
    /// <returns>Eine gefilterte Liste von Software-Assets (als Array von DTOs).</returns>
    /// <response code="200">Die Liste wurde erfolgreich abgerufen (kann auch leer sein, wenn keine Treffer gefunden wurden).</response>
    [ProducesResponseType(typeof(List<SoftwareAssetResponseDto>), StatusCodes.Status200OK)] 
    [HttpGet]
    public async Task<IActionResult> GetAllAssetsAsync([FromQuery] AssetFilterDto filter)
    {
        var assetResponses = await _service.GetAllAssetsAsync(filter);
        return HandleResult(assetResponses);
    }
    
    /// <summary>
    /// Erstellt ein neues Software-Asset und initialisiert optional dessen ausgehende Abhängigkeiten.
    /// </summary>
    /// <remarks>
    /// Wenn bei der Erstellung direkt Abhängigkeiten (Initial Dependencies) mitgegeben werden, 
    /// prüft das System vorab deren Existenz, um verwaiste Verknüpfungen (Dangling Pointers) zu verhindern.
    /// </remarks>
    /// <param name="dto">Die Metadaten des neuen Assets sowie eine optionale Liste von Ziel-IDs, von denen dieses Asset abhängt.</param>
    /// <param name="ct">Das Token zum Abbrechen der asynchronen Operation.</param>
    /// <returns>Die eindeutige GUID des neu erstellten Assets (inklusive Location-Header im HTTP 201 Response).</returns>
    /// <response code="201">Das Asset wurde erfolgreich angelegt. Die ID wird zurückgegeben.</response>
    /// <response code="400">Validierungsfehler bei den Eingabedaten.</response>
    /// <response code="404">Mindestens eine der angegebenen Ziel-IDs (Dependencies) wurde im System nicht gefunden.</response>
    [ProducesResponseType(typeof(ApiResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPost]
    public async Task<IActionResult> CreateAssetAsync([FromBody] CreateSoftwareAssetRequest dto, CancellationToken ct)
    {
        var assetResponse = await _service.CreateAssetAsync(dto, ct);
        // Nếu ông muốn trả về 201 Created (Đúng chuẩn REST)
        if (assetResponse.IsSuccess)
        {
            return CreatedAtAction(
                nameof(GetAssetDetailsByIdAsync),
                new { id = assetResponse.Value },
                ApiResponse<Guid>.Success(assetResponse.Value!));
        }

        return HandleCreatedResult(assetResponse);
    }

    /// <summary>
    /// Aktualisiert die Metadaten eines Software-Assets und synchronisiert dessen ausgehende Abhängigkeiten über eine Delta-Logik.
    /// </summary>
    /// <remarks>
    /// Diese Schnittstelle führt folgende Schritte atomar aus:
    /// 1. **Eingabe-Validierung**: Prüft das DTO und stellt sicher, dass die Routen-ID mit der DTO-ID übereinstimmt.
    /// 2. **Metadaten-Update**: Aktualisiert die grundlegenden Asset-Details (Bezeichnung, Kritikalität, Nutzerzahl etc.).
    /// 3. **Delta-Abhängigkeitslogik**: 
    ///    * Berechnet zu löschende Verbindungen via Mengenoperation (`Except` zwischen aktuellen und neuen IDs).
    ///    * Berechnet neu hinzukommende Verbindungen ebenfalls via `Except`.
    ///    * Verifiziert vor dem Hinzufügen, ob die Ziel-Assets (Target IDs) im System existieren, um die referenzielle Integrität zu wahren.
    /// </remarks>
    /// <param name="id">Die GUID des zu aktualisierenden Software-Assets (muss mit der ID im Body übereinstimmen).</param>
    /// <param name="dto">Das DTO mit den neuen Metadaten und der vollständigen Liste der gewünschten Ziel-Abhängigkeiten.</param>
    /// <param name="ct">Das Token zum Abbrechen der asynchronen Operation (CancellationToken).</param>
    /// <returns>Ein leeres Zustandsergebnis bei erfolgreicher Aktualisierung.</returns>
    /// <response code="200">Das Asset und seine Abhängigkeiten wurden erfolgreich aktualisiert.</response>
    /// <response code="400">Validierungsfehler oder ID-Mismatch zwischen Route und Payload.</response>
    /// <response code="404">Das Root-Asset oder eines der neu hinzuzufügenden Ziel-Assets wurde nicht gefunden.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAssetAsync(Guid id, [FromBody] UpdateSoftwareAssetRequest dto,
        CancellationToken ct)
    {
        if (id != dto.Id) return BadRequest(ApiResponse.Failure(AssetErrors.InvalidId));
        var assetResponse = await _service.UpdateAssetAsync(dto, ct);
        return HandleResult(assetResponse);
    }

    /// <summary>
    /// Löscht ein Software-Asset sicher (Soft-Delete) unter Berücksichtigung der Impact-Regeln.
    /// </summary>
    /// <remarks>
    /// Das Löschen wird systemseitig blockiert, falls noch eingehende Abhängigkeiten (Upstream-Verbindungen) 
    /// existieren. Ein Asset kann nur gelöscht werden, wenn keine anderen Systeme mehr davon abhängig sind.
    /// </remarks>
    /// <param name="id">Die GUID des zu löschenden Assets.</param>
    /// <param name="ct">Das Token zum Abbrechen der asynchronen Operation.</param>
    /// <returns>Ein leeres Zustandsergebnis bei erfolgreicher Löschung.</returns>
    /// <response code="200">Das Asset wurde erfolgreich gelöscht.</response>
    /// <response code="400">Das Asset kann nicht gelöscht werden (z. B. bereits gelöscht oder noch in Verwendung durch andere Systeme).</response>
    /// <response code="404">Das Asset wurde nicht gefunden.</response>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAssetAsync(Guid id, CancellationToken ct)
    {
        var assetResponse = await _service.DeleteAssetAsync(id, ct);
        return HandleResult(assetResponse);
    }
}