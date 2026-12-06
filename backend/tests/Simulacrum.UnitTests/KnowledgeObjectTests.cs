using Simulacrum.Domain.Entities;

namespace Simulacrum.UnitTests;

public class KnowledgeObjectTests
{
    [Fact]
    public void StoreWorkspaceId()
    {
        var workspace = new Workspace();

        var customConfiguration = new ObjectTypeConfiguration([], PageLayout.Standard);

        var testType = new ObjectType(workspace.Id, "Test Type", customConfiguration);

        var testObject = new KnowledgeObject(testType);

        Assert.Equal(testType.WorkspaceId, testObject.WorkspaceId);
    }

    [Fact]
    public void SetProperty()
    {
        var workspace = new Workspace();

        // This Object Type contains the following property: name "Origin", with the type `Text`
        var PropertyDefinition = new PropertyDefinition(PropertyType.Text, "Origin");
        var customConfiguration = new ObjectTypeConfiguration([PropertyDefinition], PageLayout.Standard);
        var testType = new ObjectType(workspace.Id, "Test Type", customConfiguration);

        // Set the value of property definition "Origin" to "California"
        var testObject = new KnowledgeObject(testType);
        var newText = new TextValue("California");
        testObject.SetPropertyValue(PropertyDefinition.Id, newText);

        // This should work because "California" is of type `Text`
        Assert.Equal(newText, testObject.PropertyValues[PropertyDefinition.Id]);
    }

    [Fact]
    public void SetPropertyWithWrongValueType()
    {
        var workspace = new Workspace();

        // This Object Type contains the following property: name "Image", with the type `File`
        var PropertyDefinition = new PropertyDefinition(PropertyType.File, "Image");
        var customConfiguration = new ObjectTypeConfiguration([PropertyDefinition], PageLayout.Standard);
        var testType = new ObjectType(workspace.Id, "Test Type", customConfiguration);

        // Set the value of property definition "Image" to "California"
        var testObject = new KnowledgeObject(testType);
        var newText = new TextValue("California");

        // This shouldn't work because "California" isn't of type `File`
        Assert.Throws<ArgumentException>(() =>
            testObject.SetPropertyValue(PropertyDefinition.Id, newText));

    }



}
