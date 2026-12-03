using Simulacrum.Domain.Common;

namespace Simulacrum.Domain.Entities;

public class KnowledgeObject
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string? Title { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public required ObjectType Type {get; set; }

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

}
