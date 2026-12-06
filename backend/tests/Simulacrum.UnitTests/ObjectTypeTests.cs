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

        var testWorkspace = new Workspace();

        var EventObjectType = new ObjectType(testWorkspace.Id, "Event", customConfiguration);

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

        var testWorkspace = new Workspace();

        var EventObjectType = new ObjectType(testWorkspace.Id, "Event", customConfiguration);

        // Add an already existing property name to a configuration
        Assert.Throws<ArgumentException>(() =>
            EventObjectType.AddProperty(new PropertyDefinition(PropertyType.Text, duplicatePropertyName)));
    }

    [Fact]
    public void RejectEmptyWorkspaceId()
    {
        var customConfiguration = new ObjectTypeConfiguration([], PageLayout.Standard);

        Assert.Throws<ArgumentException>(() =>
            new ObjectType(Guid.Empty, "Event", customConfiguration));
    }

    [Fact]
    public void StoreWorkspaceId()
    {
        var workspace = new Workspace();

        var customConfiguration = new ObjectTypeConfiguration([], PageLayout.Standard);

        var testType = new ObjectType(workspace.Id, "TestType", customConfiguration);

        Assert.Equal(workspace.Id, testType.WorkspaceId);
    }


}
