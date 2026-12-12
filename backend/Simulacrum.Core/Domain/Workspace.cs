namespace Simulacrum.Domain.Entities;

/// <summary>
/// Logical container for application. KnowledgeObject and ObjectType hold a reference
/// to the workspace they belong to with `WorkspaceId`. This relationship needs to be
/// mapped with Entity Framework Core using PK and FK.
/// </summary>
public class Workspace
{
    public Guid Id { get; init; } = Guid.NewGuid();
    
}
