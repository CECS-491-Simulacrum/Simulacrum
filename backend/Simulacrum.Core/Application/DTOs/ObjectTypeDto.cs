using Simulacrum.Core.Domain;

namespace Simulacrum.Core.Application.DTOs;

public class ObjectTypeDto
{
    public Guid Id { get; set; }
    public Guid WorkspaceId { get; set; }
    public string Name { get; set; }
    public ObjectTypeConfiguration Configuration { get; set; }
}