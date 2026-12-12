using Microsoft.EntityFrameworkCore;
using Simulacrum.Application.Interfaces;
using Simulacrum.Application.DTOs;
using Simulacrum.Domain.Entities;

namespace Simulacrum.Application.Services;

public class ObjectService
{
    private readonly IApplicationDbContext _dbcontext;

    public ObjectService(IApplicationDbContext dbcontext) => _dbcontext = dbcontext;
    
    // CREATE

    // create knowledgeobject from input dto, save it, and return the saved entity
    public async Task<ObjectDto?> CreateObjectAsync(CreateObjectDto request)
    {
        if (request.ObjectTypeId == Guid.Empty) throw new ArgumentException("An object type ID is required.", nameof(request));
        
        var objectType = await _dbcontext.ObjectTypes
            .SingleOrDefaultAsync(t => t.Id == request.ObjectTypeId);

        if (objectType is null) return null;

        var knowledgeObject = new KnowledgeObject(objectType);
        _dbcontext.KnowledgeObjects.Add(knowledgeObject);

        await _dbcontext.SaveChangesAsync();

        return knowledgeObject.ToDto();
    }
    
    // READ
    
    public async Task<KnowledgeObject?> RetrieveObjectByIdAsync(Guid id)       // using 'id'
    {
        var knowledgeObject = await _dbcontext.KnowledgeObjects.SingleOrDefaultAsync(x => x.Id == id);

        return knowledgeObject ?? null;
    }

    public async Task<List<ObjectTypeDto>?> RetrieveObjectTypesByWorkspaceAsync(Guid workspaceId)   // returning types via its workspace
    {
        if (workspaceId == Guid.Empty) throw new ArgumentException("A workspace ID is required.", nameof(workspaceId));

        if (!await _dbcontext.Workspaces.AnyAsync(x => x.Id == workspaceId)) return null;
        
        var objectTypes = await _dbcontext.ObjectTypes
            .Where(t => t.WorkspaceId == workspaceId)
            .ToListAsync();
        
        return objectTypes.Select(t => t.ToDto()).ToList();
    }
    
    public async Task<List<ObjectDto>?> RetrieveObjectsByObjectTypeAsync(Guid objectTypeId)
    {
        //if (!await _dbcontext.KnowledgeObjects.AnyAsync(t => t.Id == objectTypeId)) return null;
        
        //return ConfigureAwaitOptions _dbcontext.KnowledgeObjects
        //    .Where(o => o.ObjectTypeId == objectTypeId)
        //    .Select(o => new ObjectDto
        //    {
        //        Id = o.Id,
        //        WorskspaceId = o.WorkspaceId,
        //        ObjectTypeId = o.ObjectTypeId,
        //        TextContent = o.TextContent
        //   })
        //    .ToListAsync();

        if (objectTypeId == Guid.Empty)
            throw new ArgumentException("An object type ID is required.", nameof(objectTypeId));

        if (!await _dbcontext.ObjectTypes.AnyAsync(t => t.Id == objectTypeId)) return null;

        var objects = await _dbcontext.KnowledgeObjects
            .Where(o => o.ObjectTypeId == objectTypeId)
            .ToListAsync<KnowledgeObject>();

        return objects.Select(o => o.ToDto()).ToList();
    }
    
    // UPDATE
    
    // update a specific knowledgeobject (if it exists)
    public async Task<ObjectDto?>? UpdateObjectAsync(Guid id, UpdateObjectDto request)
    {
        var knowledgeObjectToUpdate = await _dbcontext.KnowledgeObjects
            .Include(x => x.Type)
            .SingleOrDefaultAsync(x => x.Id == id);
        
        // Ensuring the object exists in the database
        if (knowledgeObjectToUpdate is null) return null;
        
        // if not null, need to update the content
        knowledgeObjectToUpdate.TextContent = request.TextContent;
        
        foreach (var property in request.Properties ?? [])
            knowledgeObjectToUpdate.SetPropertyValue(property.PropertyId, property.ToDomain());
        
        await _dbcontext.SaveChangesAsync();
        return knowledgeObjectToUpdate.ToDto();
    }
    
    // DELETE
    
    // delete a specific knowledgeobject based on its id (if it exists)
    public async Task<bool> DeleteObjectAsync(Guid id)
    {
        var knowledgeObjectToDelete = await _dbcontext.KnowledgeObjects.SingleOrDefaultAsync(x => x.Id == id);
        
        // Ensuring it exists before attempting to delete
        if (knowledgeObjectToDelete is null) return false;
        
        // it exists, therefore we can safely remove it
        _dbcontext.KnowledgeObjects.Remove(knowledgeObjectToDelete);
        
        await _dbcontext.SaveChangesAsync();
        return true;
    }
}