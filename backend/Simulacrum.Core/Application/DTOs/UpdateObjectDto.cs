namespace Simulacrum.Core.Application.DTOs;

// DTO to help with PATCH
public class UpdateObjectDto
{
    public string? TextContent { get; set; }
    public List<PropertyValueDto>? Properties { get; set; }
}