using Simulacrum.Domain.Entities;

namespace Simulacrum.UnitTests;

public class ObjectTypeConfigurationTests
{
    [Fact]
    public void RejectDuplicatePropertyInstance()
    {
        var duplicateProperty = new PropertyDefinition(PropertyType.Text, "Description");

        List<PropertyDefinition> PropertyDefinitions = new()
        {
            new PropertyDefinition(PropertyType.Text, "Origin"),
            duplicateProperty,
            duplicateProperty
        };

        // Check upon initialization
        Assert.Throws<ArgumentException>(() =>
            new ObjectTypeConfiguration(PropertyDefinitions, PageLayout.Standard));
    }

    [Fact]
    public void RejectDuplicatePropertyNames()
    {
        var duplicatePropertyName = "Origin";

        List<PropertyDefinition> PropertyDefinitions = new()
        {
            new PropertyDefinition(PropertyType.Text, duplicatePropertyName),
            new PropertyDefinition(PropertyType.Text, duplicatePropertyName)
        };

        // Check upon initialization
        Assert.Throws<ArgumentException>(() =>
            new ObjectTypeConfiguration(PropertyDefinitions, PageLayout.Standard));
    }
}
