using Microsoft.EntityFrameworkCore.Storage.Json;
using Simulacrum.Domain.Entities;

namespace Simulacrum.Application.DTOs;

public static class DtoMappings
{
    public static WorkspaceDto ToDto(this Workspace workspace) => new() { Id = workspace.Id };

    public static ObjectTypeDto ToDto(this ObjectType objectType) => new()
    {
        Id = objectType.Id,
        WorkspaceId = objectType.WorkspaceId,
        Name = objectType.Name,
        Configuration = objectType.Configuration,
    };

    public static ObjectDto ToDto(this KnowledgeObject knowledgeObject) => new()
    {
        Id = knowledgeObject.Id,
        WorkspaceId = knowledgeObject.WorkspaceId,
        ObjectTypeId = knowledgeObject.ObjectTypeId,
        TextContent = knowledgeObject.TextContent,
        Properties = knowledgeObject.PropertyValues.Select(kv => kv.Value.ToDto(kv.Key)).ToList(),
    };

    // domain -> DTO
    public static PropertyValueDto ToDto(this PropertyValue value, Guid propertyId) => value switch
    {
        TextValue t => new() { PropertyId = propertyId, Kind = "text", Text = t.Text },
        FileValue f => new() { PropertyId = propertyId, Kind = "file", FileId = f.FileId },
        _ => throw new InvalidOperationException($"Unmapped property value type {value.GetType().Name}")
    };

    // DTO -> domain
    public static PropertyValue ToDomain(this PropertyValueDto dto) => dto.Kind switch
    {
        "text" => new TextValue(dto.Text ?? throw new ArgumentException("A text property needs text.")),
        "file" => dto.FileId is Guid fileId
            ? new FileValue(fileId)
            : throw new ArgumentException("A file property needs a file ID."),
        _ => throw new ArgumentException($"Unknown property kind '{dto.Kind}'.")
    };
}