using Microsoft.AspNetCore.Mvc;
using Simulacrum.Application.DTOs;
using Simulacrum.Application.Services;
using Simulacrum.Domain.Entities;

namespace Simulacrum.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class ObjectController : ControllerBase
{
    private readonly ObjectService _service;

    public ObjectController(ObjectService service) => _service = service;
    
    // GET
    [HttpGet]
    public async Task<IActionResult> GetObjects()                   // return all objects
    {
        var objects = await _service.RetrieveObjectsAsync();

        return Ok(objects);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetObjectById(Guid id)         // returning specific object with id
    {
        var knowledgeObject = await _service.RetrieveObjectByIdAsync(id);
        
        if (knowledgeObject is null) return NotFound();

        return Ok(knowledgeObject);
    }

    [HttpGet("{name}")]
    public async Task<IActionResult> GetObjectByName(string name)   // returning specific object with name
    {
        var knowledgeObject = await _service.RetrieveObjectByNameAsync(name);
        
        if (knowledgeObject is null) return NotFound();
        
        return Ok(knowledgeObject);
    }
    
    // POST
    [HttpPost]
    public async Task<ActionResult<ObjectDto>> PostObject(CreateObjectDto request)
    {
        KnowledgeObject created = await _service.CreateObjectAsync(request);

        // map created KnowledgeObject into a ObjectDto to return data in `ObjectDto` format
        ObjectDto response = new ObjectDto
        {
            Id = created.Id,
            CreatedAt = created.CreatedAt,
            Name = created.Name,
            Message = created.Message
        };

        return Ok(response);
        
    }
    
    // UPDATE
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> PutObject(Guid id, string? name, string? message)
    {
        var knowledgeObject = await _service.UpdateObjectAsync(id, name, message);
        
        if (knowledgeObject is null) return NotFound();
        
        return Ok(knowledgeObject);
    }

    // DELETE
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteObject(Guid id)
    {
        var objectDeletion = await _service.DeleteObjectAsync(id);
        
        if (objectDeletion == -1) return NotFound();
        if (objectDeletion > 0) return Ok();
        return NoContent();
    }
    
    

}
