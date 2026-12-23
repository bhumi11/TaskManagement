using Microsoft.AspNetCore.Mvc;
using TaskManagement.AppServices.Contracts;
using TaskManagement.DTO.Models.Project;

namespace TaskManagement.Api.Controllers;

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

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(CreateProjectRequestDto request, CancellationToken cancellationToken)
    {
        var newId = await projectService.CreateProjectAsync(request, TemporaryOwnerId, cancellationToken);
        var created = await projectService.GetProjectByIdAsync(newId, cancellationToken);

        // 201 Created + Location header: /api/projects/{newId}
        return CreatedAtAction(nameof(GetById), new { id = newId }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProjectRequestDto request, CancellationToken cancellationToken)
    {
        await projectService.UpdateProjectAsync(id, request, cancellationToken);
        return NoContent(); 
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await projectService.DeleteProjectAsync(id, cancellationToken);
        return NoContent(); 
    }

    [HttpGet("details")]
    public async Task<ActionResult<List<ProjectDetailsDto>>> GetDetails(CancellationToken cancellationToken)
    => Ok(await projectService.GetProjectDetailsAsync(cancellationToken));
}