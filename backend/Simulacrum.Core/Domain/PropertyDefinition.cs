namespace Simulacrum.Domain.Entities;

/** 
 * A property definition also has their own individual configuration, which   
 * is why it has a separate class to represent its own schema. 
 * 
 * Right now, we support text-only properties to be defined.
 * Ex. "Text" type with the following name ("Description")
 * 
 * Current policy:
 *  Property names cannot be blank
 */

public enum PropertyType
{
    Text
}

public class PropertyDefinition
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; private set; }
    public PropertyType Type { get; private set; }
    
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
    {
        Type = type;
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A property name is required.", nameof(name));
        }

        Name = name.Trim();
    }

    
}
