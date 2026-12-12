using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Simulacrum.Domain.Entities;

public enum PageLayout
{
    Magazine,
    Standard
}

/// <summary>
/// This class defines an object type's allowed configurations.
/// Whether it is a pre-defined or custom type, all configurations will
/// all follow the same underlying structure. An instance of this class
/// refers to a specific configuration.
/// 
/// This class's identity belongs to ObjectType (its aggregate).
/// In other words, an Object Type owns its configuration.
/// In the database, this should mean that a config should share ObjectType's PK (Id)
/// 
/// An object type can the following configurations for now:
/// - Properties (each must have unique name and ID)
/// - Default page layout (selection of any of the pre-defined types)
/// - Plural Name (can be null if not entered)
/// </summary>
public class ObjectTypeConfiguration
{
    private readonly List<PropertyDefinition> _propertyDefinitions = [];

    // Property definitions list are exposed with a read-only wrapper, so no outside mutation can happen. 
    // It holds a reference to the private list.
    public IReadOnlyCollection<PropertyDefinition> PropertyDefinitions => _propertyDefinitions.AsReadOnly();
    public string? PluralName { get; private set;} 
    public PageLayout DefaultPageLayout { get; private set;}
    
    private ObjectTypeConfiguration() { }       // EF needs this private constructor to create the object type when loading into the database
    
    /// <summary>
    /// Define a object type configuration. Having a plural name is optional.
    /// </summary>
    public ObjectTypeConfiguration(
        IReadOnlyCollection<PropertyDefinition> propertyDefinitions,
        PageLayout defaultPageLayout,
        string? pluralName = null)
    {
        // Enforce a valid configuration upon initialization.
        ArgumentNullException.ThrowIfNull(propertyDefinitions);

        // Property definitions input must each have a unique ID.
        if (propertyDefinitions.Select(p => p.Id).Distinct().Count() != propertyDefinitions.Count)
        {
            throw new ArgumentException(
                "The same instance of a property definition cannot appear in a config more than once.",
                nameof(propertyDefinitions));
        }

        // No duplicate names within an object type.
        if (propertyDefinitions.Select(p => p.Name)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count() != propertyDefinitions.Count)
        {
            throw new ArgumentException(
                "Property names must be unique within an object type.",
                nameof(propertyDefinitions));
        }

        // Update properties since list changed
        _propertyDefinitions.AddRange(propertyDefinitions);

        // The wrapper has the reference to that same private list, so it will see any changes to it.
        //PropertyDefinitions = _propertyDefinitions.AsReadOnly();

        DefaultPageLayout = defaultPageLayout;
        PluralName = string.IsNullOrWhiteSpace(pluralName) ? null : pluralName.Trim(); // normalize string
    }
    
    /// <summary>
    /// Rename an existing property within this object type configuration. 
    /// </summary>
    internal void RenameProperty(Guid propertyId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("A property needs a name", nameof(name));
        
        var property = _propertyDefinitions.SingleOrDefault(p => p.Id == propertyId);

        if (property == null)
            throw new ArgumentException("There is no matching property with that ID to replace", nameof(propertyId));

        var trimmedName = name.Trim();

        if (_propertyDefinitions.Any(p => p.Id != propertyId && 
                StringComparer.OrdinalIgnoreCase.Equals(p.Name, trimmedName)))
        {
            throw new ArgumentException("A property already has that name", nameof(name));
        }

        property.Rename(trimmedName);
    }

    /// <summary>
    /// Add a new property to this object type configuration.
    /// </summary>
    internal void AddProperty(PropertyDefinition property)
    {
        ArgumentNullException.ThrowIfNull(property);

        if (_propertyDefinitions.Any(p => p.Id == property.Id))
            throw new ArgumentException("This property already exists within this object type configuration",
                nameof(property));

        if (_propertyDefinitions.Any(p => StringComparer.OrdinalIgnoreCase.Equals(p.Name, property.Name)))
            throw new ArgumentException("A property already has this name", 
                nameof(property));

        _propertyDefinitions.Add(property);

    }

    internal void DeleteProperty(Guid propertyId)
    {
        if (propertyId == Guid.Empty)
            throw new ArgumentException("Property Id doesn't hold a reference",
                nameof(propertyId));

        var propertyToDelete = _propertyDefinitions.SingleOrDefault(p => p.Id == propertyId);

        if (propertyToDelete == null)
            throw new ArgumentException("This property doesn't exist in this configuration",
                nameof(propertyId));

        if (!propertyToDelete.CanDelete)
            throw new ArgumentException("System properties cannot be deleted.",
                nameof(propertyId));

        _propertyDefinitions.Remove(propertyToDelete);
    }
}
