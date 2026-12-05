namespace Simulacrum.Domain.Entities;

/** Aggregate root
 * An individual object type has a name and owns an associated configuration.
 * It is responsible for controlling consistency in any changes of the following configs:
 *  - ObjectTypeConfiguration
 *  - PropertyDefinition
 * 
 * An object Type can do the following:
 *  - Edit Configuration
 *  - Delete Type
 *  - Make a pre-defined type
 *  - Make a custom type (configurations will have be initialized)
 * 
 */

public class ObjectType
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; private set; }
    public ObjectTypeConfiguration Configuration { get; private set; }

    /// <summary>
    /// Create an object type with a name and configuration.
    /// </summary>
    /// <param name="name">Enter a nonblank name.</param>
    /// <param name="configuration">
    /// Pass in a object type configuration for this object type to contain.
    /// </param>
    /// <exception cref="ArgumentException">
    /// The name should not be null or contain just whitespace.
    /// </exception>
    public ObjectType(string name, ObjectTypeConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A type name is required.", nameof(name));
            
        ArgumentNullException.ThrowIfNull(configuration);

        Name = name.Trim();
        Configuration = configuration;
    }

    
}

/*
Characters,
    Locations,
    Items,
    Creatures,
    Lore,
    Organization,
    Culture,
    Systems
    */
    



