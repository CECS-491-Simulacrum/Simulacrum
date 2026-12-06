using Simulacrum.Domain.Entities;

namespace Simulacrum.UnitTests;

public class ObjectTypeTests
{
    [Fact]
    public void RejectAddDuplicatePropertyInstance()
    {
        var duplicateProperty = new PropertyDefinition(PropertyType.Text, "Description");

        List<PropertyDefinition> PropertyDefinitions = new()
        {
            new PropertyDefinition(PropertyType.Text, "Location"),
            duplicateProperty
        };

        var customConfiguration = new ObjectTypeConfiguration(PropertyDefinitions, PageLayout.Standard);

        var EventObjectType = new ObjectType("Event", customConfiguration);

        // Add duplicate property instance
        Assert.Throws<ArgumentException>(() =>
            EventObjectType.AddProperty(duplicateProperty));
    }

    [Fact]
    public void RejectAddDuplicatePropertyName()
    {
        var duplicatePropertyName = "Location";

        List<PropertyDefinition> PropertyDefinitions = new()
        {
            new PropertyDefinition(PropertyType.Text, duplicatePropertyName)
        };

        var customConfiguration = new ObjectTypeConfiguration(PropertyDefinitions, PageLayout.Standard);

        var EventObjectType = new ObjectType("Event", customConfiguration);

        // Add an already existing property name to a configuration
        Assert.Throws<ArgumentException>(() =>
            EventObjectType.AddProperty(new PropertyDefinition(PropertyType.Text, duplicatePropertyName)));
    }


}
