namespace Simulacrum.Domain.Entities;

/**
 * Make pre-defined Object Types here. Some will be inside
 * the workspace by default.
 * Factory methods are each defined explicitly per type since
 * configuration options will vary or change in the future.
 */

public static class ObjectTypeFactory
{
    public static ObjectType CreateCharacters(Guid workspaceId)
    {
        var properties = new List<PropertyDefinition>
        {
            PropertyDefinitionFactory.CreateTitleProperty(),
            new PropertyDefinition(PropertyType.Text, "Alias"),
            new PropertyDefinition(PropertyType.Text, "Species"),
            new PropertyDefinition(PropertyType.Text, "Relationships"),
        };
        
        var characterConfiguration = new ObjectTypeConfiguration(
            properties, PageLayout.Magazine, "Characters");

        return new ObjectType(workspaceId, "Character", characterConfiguration);
    }

    public static ObjectType CreateLocation(Guid workspaceId)
    {
        var properties = new List<PropertyDefinition>
        {
            PropertyDefinitionFactory.CreateTitleProperty(),
            new PropertyDefinition(PropertyType.Text, "People"),
            new PropertyDefinition(PropertyType.Text, "Status"),
            new PropertyDefinition(PropertyType.Text, "Authority")
        };
        
        var locationConfiguration = new ObjectTypeConfiguration(
            properties, PageLayout.Magazine, "Locations");

        return new ObjectType(workspaceId, "Location", locationConfiguration);
    }

    public static ObjectType CreateItem(Guid workspaceId)
    {
        var properties = new List<PropertyDefinition>
        {
            PropertyDefinitionFactory.CreateTitleProperty(),
            new PropertyDefinition(PropertyType.Text, "Category"),
            new PropertyDefinition(PropertyType.Text, "Signficance"),
            new PropertyDefinition(PropertyType.Text, "Origin")
        };
        
        var Configuration = new ObjectTypeConfiguration(
            properties, PageLayout.Magazine, "Items");
            
        return new ObjectType(workspaceId, "Item", Configuration);
    }

    public static ObjectType CreateCreatures(Guid workspaceId)
    {
        var properties = new List<PropertyDefinition>
        {
            PropertyDefinitionFactory.CreateTitleProperty(),
            new PropertyDefinition(PropertyType.Text, "Classification"),
            new PropertyDefinition(PropertyType.Text, "Loot"),
            new PropertyDefinition(PropertyType.Text, "Behavior")
        };
        
        var Configuration = new ObjectTypeConfiguration(
            properties, PageLayout.Magazine, "Creatures");
            
        return new ObjectType(workspaceId, "Creature", Configuration);
    }

    public static ObjectType CreateLore(Guid workspaceId)
    {
        var properties = new List<PropertyDefinition>
        {
            PropertyDefinitionFactory.CreateTitleProperty(),
            new PropertyDefinition(PropertyType.Text, "Domain"),
            new PropertyDefinition(PropertyType.Text, "Relations"),
            new PropertyDefinition(PropertyType.Text, "Timeline")
        };
        
        var Configuration = new ObjectTypeConfiguration(
            properties, PageLayout.Standard);
            
        return new ObjectType(workspaceId, "Lore", Configuration);
    }

    public static ObjectType CreateOrganization(Guid workspaceId)
    {
        var properties = new List<PropertyDefinition>
        {
            PropertyDefinitionFactory.CreateTitleProperty(),
            new PropertyDefinition(PropertyType.Text, "Role"),
            new PropertyDefinition(PropertyType.Text, "Goals"),
            new PropertyDefinition(PropertyType.Text, "Leadership"),
            new PropertyDefinition(PropertyType.Text, "Resources")
        };
        
        var Configuration = new ObjectTypeConfiguration(
            properties, PageLayout.Standard, "Organizations");
            
        return new ObjectType(workspaceId, "Organization", Configuration);
    }

    public static ObjectType CreateCulture(Guid workspaceId)
    {
        var properties = new List<PropertyDefinition>
        {
            PropertyDefinitionFactory.CreateTitleProperty(),
            new PropertyDefinition(PropertyType.Text, "Region"),
            new PropertyDefinition(PropertyType.Text, "Values"),
            new PropertyDefinition(PropertyType.Text, "Daily Life"),
            new PropertyDefinition(PropertyType.Text, "Faith")
        };
        
        var Configuration = new ObjectTypeConfiguration(
            properties, PageLayout.Standard);
            
        return new ObjectType(workspaceId, "Culture", Configuration);
    }

    public static ObjectType CreateSystems(Guid workspaceId)
    {
        var properties = new List<PropertyDefinition>
        {
            PropertyDefinitionFactory.CreateTitleProperty(),
            new PropertyDefinition(PropertyType.Text, "Domain"),
            new PropertyDefinition(PropertyType.Text, "Table Rules"),
            new PropertyDefinition(PropertyType.Text, "Limits"),
        };
        
        var Configuration = new ObjectTypeConfiguration(
            properties, PageLayout.Standard, "Systems");
            
        return new ObjectType(workspaceId, "System", Configuration);
    }
    
}
