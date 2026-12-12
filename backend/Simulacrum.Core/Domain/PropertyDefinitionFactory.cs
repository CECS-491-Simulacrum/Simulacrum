namespace Simulacrum.Domain.Entities;

/// <summary>
/// Create pre-defined properties.
/// </summary>
public static class PropertyDefinitionFactory
{
    public static PropertyDefinition CreateTitleProperty()
    {
        return new PropertyDefinition(PropertyType.Text, PropertyRole.System, "Title");
    }

    public static PropertyDefinition CreateFileProperty()
    {
        return new PropertyDefinition(PropertyType.File, PropertyRole.System, "File");
    }

}
