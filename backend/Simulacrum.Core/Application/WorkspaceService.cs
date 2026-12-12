using Microsoft.EntityFrameworkCore;
using Simulacrum.Application.Interfaces;
using Simulacrum.Application.DTOs;
using Simulacrum.Domain.Common;
using Simulacrum.Domain.Entities;

namespace Simulacrum.Application.Services;
public class WorkspaceService
{
    private readonly IApplicationDbContext _dbcontext;
    
    public WorkspaceService(IApplicationDbContext dbcontext) => _dbcontext = dbcontext;
    
    // CREATE
    
    // READ
    public async Task<WorkspaceDto> RetrieveCurrentWorkspaceAsync()       // should return current workspace
    {
        var workspace = await _dbcontext.Workspaces
            .OrderBy(x => x.Id)
            .FirstOrDefaultAsync();

        if (workspace == null)
        {
            workspace = new Workspace();
            _dbcontext.Workspaces.Add(workspace);

            // Adding pre-defined types
            _dbcontext.ObjectTypes.AddRange(
                ObjectTypeFactory.CreateCharacters(workspace.Id),
                ObjectTypeFactory.CreateLocation(workspace.Id),
                ObjectTypeFactory.CreateItem(workspace.Id),
                ObjectTypeFactory.CreateCreatures(workspace.Id),
                ObjectTypeFactory.CreateLore(workspace.Id),
                ObjectTypeFactory.CreateOrganization(workspace.Id),
                ObjectTypeFactory.CreateCulture(workspace.Id),
                ObjectTypeFactory.CreateSystems(workspace.Id));
            
            await _dbcontext.SaveChangesAsync();
        }
        
        return workspace.ToDto();
    }
    
    // UPDATE
    
    // DELETE
    
}