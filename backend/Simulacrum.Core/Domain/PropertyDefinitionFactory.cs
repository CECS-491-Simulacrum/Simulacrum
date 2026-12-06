namespace Simulacrum.Domain.Entities;

/**
 * Make pre-defined Object Types here. Some will be inside
 * the workspace by default.
 * Factory methods are each defined explicitly per type since
 * configuration options will vary or change in the future.
 */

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
