using Microsoft.AspNetCore.Mvc;
using Simulacrum.Application.DTOs;
using Simulacrum.Application.Services;
using Simulacrum.Domain.Entities;

namespace Simulacrum.Api.Controllers;

[ApiController]
[Route("objects")]
public class ObjectController : ControllerBase
{
    private readonly ObjectService _service;

    public ObjectController(ObjectService service) => _service = service;
    
    // GET
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetObjectById(Guid id)         // returning specific object with id
    {
        var knowledgeObject = await _service.RetrieveObjectByIdAsync(id);
        
        if (knowledgeObject is null) return NotFound();

        return Ok(knowledgeObject);
    }

    [HttpGet("/object-types/{objectTypeId}/objects")]
    public async Task<ActionResult<List<ObjectDto>>> GetObjectsByObjectType(Guid objectTypeId)
    {
        var knowledgeObjects = await _service.RetrieveObjectsByObjectTypeAsync(objectTypeId);

        return Ok(knowledgeObjects);
    }
    
    // POST
    [HttpPost]
    public async Task<ActionResult<ObjectDto>> PostObject(CreateObjectDto request)
    {
        var created = await _service.CreateObjectAsync(request);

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
    [HttpPatch("{id:guid}")]
    public async Task<ActionResult<ObjectDto>> PatchObject(Guid id, UpdateObjectDto request)
    {
        try
        {
            var toUpdate = await _service.UpdateObjectAsync(id, request);
            if (toUpdate is null) return NotFound();
            return Ok(toUpdate);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // DELETE
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteObject(Guid id)
    {
        var canDelete = await _service.DeleteObjectAsync(id);

        return canDelete ? NoContent() : NotFound();
    }
    
    

}
