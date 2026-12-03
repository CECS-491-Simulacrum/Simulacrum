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

        if (knowledgeObject == null) return null;
        
        return knowledgeObject;
    }

    public async Task<KnowledgeObject>? RetrieveObjectByNameAsync(string name)   // using 'name'
    {
        var knowledgeObject = await _dbcontext.KnowledgeObjects.SingleOrDefaultAsync(x => x.Name == name);
        
        if (knowledgeObject == null) return null;
        
        return knowledgeObject;
    }
    
    // update a specific knowledgeobject (if it exists)
    //public async Task<KnowledgeObject> UpdateObjectAsync()
    //{
        
    //}
}