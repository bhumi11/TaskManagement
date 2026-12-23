using Microsoft.AspNetCore.Mvc;
using TaskManagement.AppServices.Contracts;
using TaskManagement.DTO.Models.Project;
using Microsoft.AspNetCore.Authorization;
using TaskManagement.Api.Extensions;
using TaskManagement.Resources.Utils;
namespace TaskManagement.Api.Controllers;

[Authorize] 
[ApiController]
[Route("api/projects")]
public class ProjectsController(IProjectService projectService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await projectService.GetProjectsAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectDto>> GetById(int id, CancellationToken cancellationToken)
    => Ok(await projectService.GetProjectByIdAsync(id, cancellationToken));

    // TEMPORARY: replaced with the logged-in user's id in Step 12 (JWT)
    private const int TemporaryOwnerId = 1;

    [Authorize(Policy = AppConstants.Policies.HasUserId)]
    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(CreateProjectRequestDto request, CancellationToken cancellationToken)
    {
        var newId = await projectService.CreateProjectAsync(request, User.GetUserContext().Id, cancellationToken);        var created = await projectService.GetProjectByIdAsync(newId, cancellationToken);

        // 201 Created + Location header: /api/projects/{newId}
        return CreatedAtAction(nameof(GetById), new { id = newId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProjectRequestDto request, CancellationToken cancellationToken)
    {
        var user = User.GetUserContext();
        await projectService.UpdateProjectAsync(id, request, user.Id, user.IsAdmin, cancellationToken);

        return NoContent(); 
    }

    [Authorize(Roles = AppConstants.Roles.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await projectService.DeleteProjectAsync(id, cancellationToken);
        return NoContent(); 
    }

    [Authorize(Policy = AppConstants.Policies.AdminOnly)]
    [HttpGet("details")]
    public async Task<ActionResult<List<ProjectDetailsDto>>> GetDetails(CancellationToken cancellationToken)
    => Ok(await projectService.GetProjectDetailsAsync(cancellationToken));
}