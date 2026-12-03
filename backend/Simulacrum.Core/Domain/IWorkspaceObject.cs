namespace Simulacrum.Domain.Common;

// WIP, no implementations yet
public interface IWorkspaceObject
{
    public Guid Id { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public string? Message { get; set; }
    public string? Name { get; set; }
}
