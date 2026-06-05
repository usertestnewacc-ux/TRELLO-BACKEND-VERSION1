using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrelloCloneAPI.DTOs;
using TrelloCloneAPI.Services;

namespace TrelloCloneAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkspacesController : ControllerBase
{
    private readonly IWorkspaceService _workspaceService;

    public WorkspacesController(IWorkspaceService workspaceService)
    {
        _workspaceService = workspaceService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var workspaces = await _workspaceService.GetAllAsync();
        return Ok(workspaces);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var workspace = await _workspaceService.GetByIdAsync(id);
        return workspace is null ? NotFound() : Ok(workspace);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateWorkspaceDto dto)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userIdStr, out var userId))
            dto = dto with { OwnerId = userId };

        var workspace = await _workspaceService.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = workspace.Id }, workspace);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateWorkspaceDto dto)
    {
        var workspace = await _workspaceService.UpdateAsync(id, dto);
        return workspace is null ? NotFound() : Ok(workspace);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _workspaceService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("members")]
    public async Task<IActionResult> AddMember(CreateWorkspaceMemberDto dto)
    {
        var member = await _workspaceService.AddMemberAsync(dto);
        return CreatedAtAction(nameof(AddMember), new { id = member.Id }, member);
    }
}

