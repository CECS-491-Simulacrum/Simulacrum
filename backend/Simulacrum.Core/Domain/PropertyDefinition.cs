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
        Name = name;
    }

    internal void Rename(string name)
    {
        Name = name;
    }
    
}
