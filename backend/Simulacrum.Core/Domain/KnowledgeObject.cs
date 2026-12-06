using Simulacrum.Domain.Common;

namespace Simulacrum.Domain.Entities;

public class KnowledgeObject
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid WorkspaceId { get; private set; }
    public string? Title { get; private set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public ObjectType Type {get; private set; }

    // Property values are stored per-object, so an instance should manage these values. 
    // Property<PropertyDefinition.Id, value>
    private readonly Dictionary<Guid, string> _propertyValues = new();

    // Store dynamic JSON content, consider using different type (JsonNodes?)
    private string? _textContent; 

    public string? TextContent
    {
        get => _textContent;
        set
        {
            if (value is not null)
                _textContent = value;
        }

    }
    public KnowledgeObject(ObjectType type, string? title)
    {
        if (type is null)
        {
            throw new ArgumentNullException(
                nameof(type),
                "A knowledge object must belong to an object type");
        }
        
        Type = type;
        WorkspaceId = type.WorkspaceId;
        Title = title;
    }

    // Change Object Type

    // Add Tag (new Object Type)

}
