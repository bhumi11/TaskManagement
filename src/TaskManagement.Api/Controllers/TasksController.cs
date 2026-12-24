using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.AppServices.Contracts;
using TaskManagement.DTO.Models.Task;
using TaskManagement.DTO.Utility;

namespace TaskManagement.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/projects/{projectId:int}/tasks")]   // tasks always live under a project
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class TasksController(ITaskService taskService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PagedResult<TaskDto>>> GetAll(
        int projectId, [FromQuery] TaskQueryParameters parameters, CancellationToken cancellationToken)
        => Ok(await taskService.GetTasksAsync(projectId, parameters, cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<TaskDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDetailsDto>> GetById(int projectId, int id, CancellationToken cancellationToken)
        => Ok(await taskService.GetTaskByIdAsync(projectId, id, cancellationToken));

    [HttpPost]
    [ProducesResponseType<TaskDetailsDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDetailsDto>> Create(
        int projectId, CreateTaskRequestDto request, CancellationToken cancellationToken)
    {
        var newId = await taskService.CreateTaskAsync(projectId, request, cancellationToken);
        var created = await taskService.GetTaskByIdAsync(projectId, newId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { projectId, id = newId }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int projectId, int id, UpdateTaskRequestDto request, CancellationToken cancellationToken)
    {
        await taskService.UpdateTaskAsync(projectId, id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int projectId, int id, CancellationToken cancellationToken)
    {
        await taskService.DeleteTaskAsync(projectId, id, cancellationToken);
        return NoContent();
    }
}
