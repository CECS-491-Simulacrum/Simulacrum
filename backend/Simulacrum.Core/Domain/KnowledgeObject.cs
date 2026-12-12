using Simulacrum.Domain.Common;
using System.Collections.ObjectModel;

namespace Simulacrum.Domain.Entities;

/// <summary>
/// KnowledgeObject references the Workspace it's in from the ObjectType it belongs to. 
/// </summary>
public class KnowledgeObject
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid WorkspaceId { get; private set; }
    public Guid ObjectTypeId { get; private set; }
    public ObjectType Type {get; private set; }

    // Property values are stored per-object, so an instance should manage their own values. 
    // Property<PropertyDefinition.Id, PropertyValue>
    private Dictionary<Guid, PropertyValue> _propertyValues = new();

    // read-only wrapper around existing dictionary for outside code to read entries
    public IReadOnlyDictionary<Guid, PropertyValue> PropertyValues => _propertyValues.AsReadOnly();

    // Store dynamic JSON content, consider using different type (JsonNodes?)
    private string? _textContent; 

    public string? TextContent
    {
        get => _textContent;
        set
        {
            if (value is not null)
                _textContent = value;
        }

    }

    private KnowledgeObject() { }           // EF needs this private constructor to build private properties in the database

    public KnowledgeObject(ObjectType type)
    {
        if (type is null)
        {
            throw new ArgumentNullException(
                nameof(type),
                "A knowledge object must belong to an object type");
        }
        
        Type = type;
        ObjectTypeId = type.Id;
        WorkspaceId = type.WorkspaceId;

        //PropertyValues = new ReadOnlyDictionary<Guid, PropertyValue>(_propertyValues);
    }

    /// <summary>
    /// Update an object's property to have a value, or an updated value.
    /// </summary>
    public void SetPropertyValue(Guid propertyId, PropertyValue propertyValue)
    {
        ArgumentNullException.ThrowIfNull(propertyValue);

        var PropertyDefinition = Type.Configuration.PropertyDefinitions
            .SingleOrDefault(p => p.Id == propertyId);

        if (PropertyDefinition == null)
            throw new ArgumentException("The property doesn't exist for this object's type",
                nameof(propertyId));

        // Check if property value has the correct type
        bool isValid = PropertyDefinition.Type switch
        {
            PropertyType.Text => propertyValue is TextValue,
            PropertyType.File => propertyValue is FileValue,
            _ => false
        };

        if (!isValid)
        {
            throw new ArgumentException("Value does not match the property",
                nameof(propertyValue));
        }

        _propertyValues[propertyId] = propertyValue;
    }

    /// <summary>
    /// Set an object's title, stored in its "Title" property.
    /// </summary>
    public void SetTitle(string title)
    {
        var titleProperty = Type.Configuration.PropertyDefinitions
            .SingleOrDefault(p => p.IsSystem && p.Name == "Title");

        if (titleProperty == null) // can't be null
            throw new ArgumentException("This object has no title property.", nameof(title));

        SetPropertyValue(titleProperty.Id, new TextValue(title));
    }

}
