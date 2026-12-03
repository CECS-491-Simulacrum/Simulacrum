using Microsoft.EntityFrameworkCore;
using Simulacrum.Application.Interfaces;
using Simulacrum.Application.DTOs;
using Simulacrum.Domain.Entities;

namespace Simulacrum.Application.Services;

public class ObjectService
{
    private readonly IApplicationDbContext _dbcontext;

    public ObjectService(IApplicationDbContext dbcontext) => _dbcontext = dbcontext;

    // create knowledgeobject from input dto, save it, and return the saved entity
    public async Task<KnowledgeObject> CreateObjectAsync(CreateObjectDto request)
    {
        var knowledgeObject = new KnowledgeObject
        {
            Name = request.Name,
            Message = request.Message,
        };

        _dbcontext.KnowledgeObjects.Add(knowledgeObject); // track for insertion

        await _dbcontext.SaveChangesAsync(); // persist added changes

        return knowledgeObject;
    }
    
    // retrieve knowledgeObject(s) from database
    public async Task<List<KnowledgeObject>> RetrieveObjectsAsync()         // returning list of all
    {
        var allObjects = await _dbcontext.KnowledgeObjects.ToListAsync();
        
        return allObjects;
    }
    
    public async Task<KnowledgeObject>? RetrieveObjectByIdAsync(Guid id)       // using 'id'
    {
        var knowledgeObject = await _dbcontext.KnowledgeObjects.SingleOrDefaultAsync(x => x.Id == id);

        return knowledgeObject ?? null;
    }

    public async Task<KnowledgeObject>? RetrieveObjectByNameAsync(string name)   // using 'name'
    {
        var knowledgeObject = await _dbcontext.KnowledgeObjects.SingleOrDefaultAsync(x => x.Name == name);
        
        return knowledgeObject ?? null;
    }
    
    // update a specific knowledgeobject (if it exists)
    public async Task<KnowledgeObject>? UpdateObjectAsync(Guid id, string? name, string? message)
    {
        var knowledgeObjectToUpdate = await _dbcontext.KnowledgeObjects.SingleOrDefaultAsync(x => x.Id == id);
        
        // Ensuring the object exists in the database
        if (knowledgeObjectToUpdate is null) return null;
        
        // if not null, update the object's information with the input value
        if (name is not null && name != knowledgeObjectToUpdate.Name) knowledgeObjectToUpdate.Name = name;
        if (message is not null && message != knowledgeObjectToUpdate.Message) knowledgeObjectToUpdate.Message = message;
        
        await _dbcontext.SaveChangesAsync();
        return knowledgeObjectToUpdate;
    }
    
    // delete a specific knowledgeobject based on its id (if it exists)
    public async Task<int> DeleteObjectAsync(Guid id)
    {
        var knowledgeObjectToDelete = await _dbcontext.KnowledgeObjects.SingleOrDefaultAsync(x => x.Id == id);
        
        // Ensuring it exists before attempting to delete
        if (knowledgeObjectToDelete is null) return -1;
        
        // it exists, therefore we can safely remove it
        _dbcontext.KnowledgeObjects.Remove(knowledgeObjectToDelete);
        
        return await _dbcontext.SaveChangesAsync();
    }
}