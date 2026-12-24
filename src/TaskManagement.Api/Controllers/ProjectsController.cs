using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.Extensions;
using TaskManagement.AppServices.Contracts;
using TaskManagement.DTO.Models.Project;
using TaskManagement.Resources.Utils;

namespace TaskManagement.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/projects")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class ProjectsController(IProjectService projectService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<ProjectDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProjectDto>>> GetAll(CancellationToken cancellationToken)
        => Ok(await projectService.GetProjectsAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<ProjectDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProjectDto>> GetById(int id, CancellationToken cancellationToken)
        => Ok(await projectService.GetProjectByIdAsync(id, cancellationToken));

    [Authorize(Policy = AppConstants.Policies.HasUserId)]
    [HttpPost]
    [ProducesResponseType<ProjectDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ProjectDto>> Create(CreateProjectRequestDto request, CancellationToken cancellationToken)
    {
        var newId = await projectService.CreateProjectAsync(request, User.GetUserContext().Id, cancellationToken);
        var created = await projectService.GetProjectByIdAsync(newId, cancellationToken);

        // 201 Created + Location header: /api/projects/{newId}
        return CreatedAtAction(nameof(GetById), new { id = newId }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateProjectRequestDto request, CancellationToken cancellationToken)
    {
        var user = User.GetUserContext();
        await projectService.UpdateProjectAsync(id, request, user.Id, user.IsAdmin, cancellationToken);

        return NoContent();
    }

    [Authorize(Roles = AppConstants.Roles.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await projectService.DeleteProjectAsync(id, cancellationToken);
        return NoContent();
    }

    [Authorize(Policy = AppConstants.Policies.AdminOnly)]
    [HttpGet("details")]
    [ProducesResponseType<List<ProjectDetailsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<List<ProjectDetailsDto>>> GetDetails(CancellationToken cancellationToken)
        => Ok(await projectService.GetProjectDetailsAsync(cancellationToken));
}
