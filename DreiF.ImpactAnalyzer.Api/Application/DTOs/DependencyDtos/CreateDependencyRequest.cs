namespace DreiF.ImpactAnalyzer.Api.Application.DTOs.DependencyDtos;

public class CreateDependencyRequest
{
    // Thằng đi gọi (A)
    public Guid QuellAssetId { get; set; } 
    
    // Thằng bị gọi (B)
    public Guid ZielAssetId { get; set; }  
    
    // Bối cảnh gọi (Ví dụ: "REST API", "Kafka Event", "DB Query")
    public string Nutzungskontext { get; set; } = string.Empty; 
    
    // Có quan trọng tới mức chết thằng B thì thằng A chết theo không?
    public bool IstKritisch { get; set; } 
}