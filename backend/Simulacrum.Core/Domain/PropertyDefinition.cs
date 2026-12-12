namespace Simulacrum.Domain.Entities;

public enum PropertyType
{
    Text,
    File,
    Date // public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public enum PropertyRole
{
    System,
    Custom
}

/// <summary>
/// A property definition is a separate class to represent its own schema
/// or configuration. Property names cannot be blank.
/// </summary>
public class PropertyDefinition
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public PropertyRole Role { get; private set; }
    public bool IsSystem => Role != PropertyRole.Custom;
    public bool CanDelete => !IsSystem;
    public bool CanRename => !IsSystem;
    private string _name = "";
    public string Name 
    { 
        get => _name; 
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("A property name is required.", nameof(value));
            }

            _name = value.Trim();
        }
    }
    public PropertyType Type { get; private set; }
    
    private PropertyDefinition() { }            // EF needs this private constructor to create the property definition when loading into the database
    
    /// <summary>
    /// Define a specific property. A property needs a type, which 
    /// will determine what kind of values are accepted, and a name 
    /// to be associated with.
    /// Ex. "Text" type with the following name ("Description:")
    /// </summary>
    /// <param name="type">Pass in supported enum values of PropertyType</param>
    /// <param name="name">Pass in a name that you want the property to be called</param>
    /// <exception cref="ArgumentException">A property needs a name to be associated with.</exception>
    public PropertyDefinition(PropertyType type, string name)
        : this(type, PropertyRole.Custom, name) {}

    public PropertyDefinition(PropertyType type, PropertyRole role, string name)
    {
        Type = type;
        Role = role;
        Name = name;
    }

    internal void Rename(string name)
    {
        if (!CanRename)
            throw new ArgumentException("This system property can't be renamed.");
        Name = name;
    }
}
