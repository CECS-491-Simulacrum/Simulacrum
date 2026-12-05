namespace Simulacrum.Domain.Entities;

public class Workspace
{
    public Guid Id { get; init; } = Guid.NewGuid();

    private readonly List<KnowledgeObject> _knowledgeObjects = [];


    
}
