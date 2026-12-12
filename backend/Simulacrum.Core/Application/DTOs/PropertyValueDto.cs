namespace Simulacrum.Core.Application.DTOs;

public class PropertyValueDto
{
    public Guid PropertyId { get; set; }
    public string Kind {  get; set; }
    public string? Text { get; set; }
    public Guid? FileId { get; set; }
    
}