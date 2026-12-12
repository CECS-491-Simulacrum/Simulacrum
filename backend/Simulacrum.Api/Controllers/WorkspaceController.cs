using Microsoft.AspNetCore.Mvc;
using Simulacrum.Application.DTOs;
using Simulacrum.Application.Services;
using Simulacrum.Domain.Entities;

namespace Simulacrum.Api.Controllers;

[ApiController]
[Route("workspaces")]
public class WorkspaceController : ControllerBase
{
    private readonly WorkspaceService _service;
    
    public WorkspaceController(WorkspaceService service)  => _service = service;
    
    // GET
    [HttpGet("current")]        // `GET /workspaces/current`
    public async Task<ActionResult<WorkspaceDto>> GetCurrentWorkspace()
    {
        var workspace = await _service.RetrieveCurrentWorkspaceAsync();
        return Ok(workspace);
    }
    
    // POST
    
    // UPDATE
    
    // DELETE

}
