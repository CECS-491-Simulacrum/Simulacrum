using System.Runtime.InteropServices;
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

    [HttpGet("/object-types/{objectTypeId:guid}/objects")]       
    public async Task<ActionResult<List<ObjectDto>>> GetObjectsByObjectType(Guid objectTypeId)              // returning objects of specified type
    {
        try
        {
            var knowledgeObjects = await _service.RetrieveObjectsByObjectTypeAsync(objectTypeId);
            if (knowledgeObjects is null) return NotFound();

            return Ok(knowledgeObjects);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        
    }

    [HttpGet("/workspaces/{workspaceId:guid}/object-types")]
    public async Task<ActionResult<List<ObjectTypeDto>>> GetObjectTypesByWorkspaceId(Guid workspaceId)      // returning object types from a specified workspace
    {
        try
        {
            var objectTypes = await _service.RetrieveObjectTypesByWorkspaceAsync(workspaceId);
            if (objectTypes is null) return NotFound();

            return Ok(objectTypes);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    // POST
    [HttpPost]
    public async Task<ActionResult<ObjectDto>> PostObject(CreateObjectDto request)      // creating an object via a specified object type
    {
        try
        { 
            var created = await _service.CreateObjectAsync(request);
            if (created is null) return NotFound();

            return CreatedAtAction(nameof(GetObjectById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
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
