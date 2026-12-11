using Simulacrum.Domain.Entities;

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
