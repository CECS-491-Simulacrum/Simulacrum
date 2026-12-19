using Simulacrum.Application.Interfaces;
using Simulacrum.Domain.Entities;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;

using Microsoft.EntityFrameworkCore;

namespace Simulacrum.Infrastructure.Persistence;

/** Additional reference from this repository:
 * https://github.com/jasontaylordev/CleanArchitecture/blob/main/src/Infrastructure/Data/ApplicationDbContext.cs
 *
 * Data annotations or fluent API to configure a model:
 * https://learn.microsoft.com/en-us/ef/core/modeling/#use-fluent-api-to-configure-a-model
 *
 * Migrations Overview (for code-first database):
 * https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/?tabs=dotnet-core-cli
 */
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private static readonly JsonSerializerOptions PropertyValueJsonOptions = new()
    {
        AllowOutOfOrderMetadataProperties = true
    };

    // receive configuration info like connection string & provider through DI
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<KnowledgeObject> KnowledgeObjects => Set<KnowledgeObject>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<ObjectType> ObjectTypes => Set<ObjectType>();

    // Setting the foreign keys for ObjectType and KnowledgeObject
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ObjectType>(b =>
        {
            b.HasOne<Workspace>().WithMany()
                .HasForeignKey(t => t.WorkspaceId)
                .IsRequired().OnDelete(DeleteBehavior.Cascade);

            b.OwnsOne(t => t.Configuration, c =>
            {
                c.ToJson();
                c.OwnsMany(x => x.PropertyDefinitions);
            });
        });
        
        modelBuilder.Entity<KnowledgeObject>(b =>
        {
            b.HasOne(o => o.Type).WithMany()
                .HasForeignKey(o => o.ObjectTypeId)
                .IsRequired().OnDelete(DeleteBehavior.Cascade);
            
            b.HasOne<Workspace>().WithMany()
                .HasForeignKey(o => o.WorkspaceId)
                .IsRequired().OnDelete(DeleteBehavior.Cascade);
            
            b.Ignore(o => o.PropertyValues);
            
            b.Property<Dictionary<Guid, PropertyValue>>("_propertyValues")
                .HasColumnName("PropertyValues")
                .HasColumnType("jsonb")
                .HasConversion(
                    v => JsonSerializer.Serialize(v, PropertyValueJsonOptions),     // turn into a JSON string upon saving
                    v => JsonSerializer.Deserialize<Dictionary<Guid, PropertyValue>>(v, PropertyValueJsonOptions)       // turn JSON string back into a dictionary upon loading
                                ?? new Dictionary<Guid, PropertyValue>())
                .Metadata.SetValueComparer(new ValueComparer<Dictionary<Guid, PropertyValue>>(
                    (a, b) =>           // checking if two dictionaries contain same entries
                        (a == null && b == null) ? true :       // if both null, they're the same
                        (a == null || b == null) ? false :      // if only one is null, they're not the same
                        (a.Count == b.Count) ? a.All(kv => b.ContainsKey(kv.Key) && (b[kv.Key] == kv.Value)) : false,
                    v => v.Aggregate(0, (hash, kv) => HashCode.Combine(hash, kv.Key, kv.Value)),        // combining keys and values for dictionaries that are equal
                    v => new Dictionary<Guid, PropertyValue>(v)));
        });
    }

    // no specific configurations are made, so EF uses default mapping for KnowledgeObjects
    // customize the mappings with fluent API or data annotations
    // after any model changes, generate and apply a migration. they're like git changes to the database
    // refer to the developer guide for migration instructions

}