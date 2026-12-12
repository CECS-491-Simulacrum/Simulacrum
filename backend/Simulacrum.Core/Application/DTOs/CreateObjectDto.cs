using Simulacrum.Domain.Entities;

namespace Simulacrum.Application.DTOs;

// API input, this dto is used by ObjectService to create a KnowledgeObject
public class CreateObjectDto
{
    public Guid ObjectTypeId { get; set; }
    
    // Optional
    public string? Title { get; set; }
    public string? TextContent { get; set; }
}