using Simulacrum.Core.Domain;

namespace Simulacrum.UnitTests;

public class PropertyDefinitionTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void RejectBlankPropertyName(string name)
    {
        Assert.Throws<ArgumentException>(() =>
            new PropertyDefinition(PropertyType.Text, name));

    }
}
