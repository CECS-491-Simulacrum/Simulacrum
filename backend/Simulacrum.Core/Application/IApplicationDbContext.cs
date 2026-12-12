using Microsoft.EntityFrameworkCore;
using Simulacrum.Core.Domain;

namespace Simulacrum.Core.Application;

public interface IApplicationDbContext
{
    DbSet<KnowledgeObject> KnowledgeObjects { get; }
    DbSet<Workspace> Workspaces { get; }
    DbSet<ObjectType> ObjectTypes { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}