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
    
    // GET commands
    [HttpGet]
    public async Task<IActionResult> GetObjects()           // return all objects
    {
        var objects = await _service.RetrieveObjectsAsync();

        return Ok(objects);
    }

    //[HttpGet("{id}")]
    //public async Task<IActionResult> GetObject(Guid id)     // returning specific object with id
    //{
        
    //}
    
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

    /*
    [HttpPut("{id}")]
    public async Task<IActionResult<ObjectDto>> PutObject(Guid id)
    {
        
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteObject(Guid id)
    {
        
    }
    
    */

}
