namespace Simulacrum.Domain.Entities;

/// <summary>
/// An Object Type is an aggregate root. Meaning it is responsible for controlling
/// and managing operations for its own configuration. Any changes to the configuration
/// goes here, including changes to PropertyDefinitions (owned by ObjectTypeConfiguration).
/// </summary>
public class ObjectType
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid WorkspaceId { get; private set; }
    public string Name { get; private set; }
    public ObjectTypeConfiguration Configuration { get; private set; }
    
    private ObjectType() { }        // EF needs this private constructor to build private properties in the database

    /// <summary>
    /// Create an object type with a non-blank name and configuration.
    /// </summary>
    public ObjectType(Guid workspaceId, string name, ObjectTypeConfiguration configuration)
    {
        if (workspaceId == Guid.Empty)
            throw new ArgumentException("A workspace ID is required", nameof(workspaceId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A type name is required.", nameof(name));
            
        ArgumentNullException.ThrowIfNull(configuration);

        WorkspaceId = workspaceId;
        Name = name.Trim();
        Configuration = configuration;
    }

    public void RenameProperty(Guid propertyId, string name)
    {
        Configuration.RenameProperty(propertyId, name);
    }

    public void AddProperty(PropertyDefinition property)
    {
        Configuration.AddProperty(property);
    }

    public void DeleteProperty(Guid propertyId)
    {
        Configuration.DeleteProperty(propertyId);
    }

    
}
    



