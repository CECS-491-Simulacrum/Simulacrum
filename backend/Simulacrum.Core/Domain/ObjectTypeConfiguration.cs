namespace Simulacrum.Domain.Entities;

/** This class defines the schema of an object type's allowed configurations.
 * Whether it is a pre-defined or custom type, all configurations will
 * all follow the same underlying structure. An instance of this class
 * refers to a specific configuration.
 * 
 * An ObjectType owns a configuration, unique configs are identified
 * by their corresponding ObjectType, so that's why the ID aren't supplied per config.
 * 
 * An object type can the following configurations for now:
 *  - Properties (pre-defined types)
 *  - Default page layout (selection of any of the pre-defined types)
 *  - Plural Name (can be null if not entered)
 */

public enum PageLayout
{
    Magazine,
    Standard
}

public class ObjectTypeConfiguration
{
    public IReadOnlyCollection<PropertyDefinition> PropertyDefinitions { get; private set;} = [];
    public string? PluralName { get; private set;} 
    public PageLayout DefaultPageLayout { get; private set;}
    
    /// <summary>
    /// Define a object type configuration. 
    /// </summary>
    /// <param name="propertyDefinitions">Pass in a list of properties this config should have</param>
    /// <param name="defaultPageLayout"></param>
    /// <param name="pluralName"></param>
    public ObjectTypeConfiguration(
        IReadOnlyCollection<PropertyDefinition> propertyDefinitions,
        PageLayout defaultPageLayout,
        string? pluralName = null)
    {
        // Enforce a valid configuration upon initialization.
        ArgumentNullException.ThrowIfNull(propertyDefinitions);

        var definitions = propertyDefinitions.ToArray();

        // Property definitions must be unique and not have duplicate names within an object type.
        if (definitions.Select(p => p.Id).Distinct().Count() != definitions.Length)
        {
            throw new ArgumentException(
                "The same instance of a property definition cannot appear in a config more than once.",
                nameof(propertyDefinitions));
        }

        if (definitions.Select(p => p.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count() != definitions.Length)
        {
            throw new ArgumentException(
                "Property names must be unique within an object type.",
                nameof(propertyDefinitions));
        }

        PropertyDefinitions = Array.AsReadOnly(definitions); // read-only wrapper


        DefaultPageLayout = defaultPageLayout;
        PluralName = string.IsNullOrWhiteSpace(pluralName) ? null : pluralName.Trim(); // normalize string
    }
    
}
