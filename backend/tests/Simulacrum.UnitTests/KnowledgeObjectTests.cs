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

        var testObject = new KnowledgeObject(testType, "Test");

        Assert.Equal(testType.WorkspaceId, testObject.WorkspaceId);
    }



}
