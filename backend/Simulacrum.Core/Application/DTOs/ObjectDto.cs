namespace Simulacrum.Core.Application.DTOs;

// backend output, ObjectController maps a created KnowledgeObject into a response of this data type
public class ObjectDto
{
    public Guid Id { get; set; }
    public Guid WorkspaceId { get; set; }
    public Guid ObjectTypeId { get; set; }
    public string? TextContent { get; set; }
    public List<PropertyValueDto> Properties { get; set; }
}