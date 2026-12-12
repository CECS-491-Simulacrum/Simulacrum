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
        Properties = knowledgeObject.Properties,
    };
}