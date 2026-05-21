namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.ReportDtos;

public class CycleDetailsDto
{
    public string CyclePath { get; set; } = string.Empty; // Ví dụ: "App A -> API B -> DB C -> App A"
    public List<DependencyEdgeDto> Edges { get; set; } = new();
    public string HighestKritikalitaet { get; set; } = string.Empty; // Để biết mức rủi ro cao nhất trong vòng lặp
    public string MermaidMarkup { get; set; } = string.Empty;
}