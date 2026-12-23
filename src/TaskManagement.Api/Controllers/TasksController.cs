using Microsoft.AspNetCore.Mvc;
using TaskManagement.AppServices.Contracts;
using TaskManagement.DTO.Models.Task;
using TaskManagement.DTO.Utility;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId:int}/tasks")]   // tasks always live under a project
public class TasksController(ITaskService taskService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<TaskDto>>> GetAll(
        int projectId, [FromQuery] TaskQueryParameters parameters, CancellationToken cancellationToken)
    {
        var result = await taskService.GetTasksAsync(projectId, parameters, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskDetailsDto>> GetById(int projectId, int id, CancellationToken cancellationToken)
    {
        var task = await taskService.GetTaskByIdAsync(projectId, id, cancellationToken);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskDetailsDto>> Create(
        int projectId, CreateTaskRequestDto request, CancellationToken cancellationToken)
    {
        var newId = await taskService.CreateTaskAsync(projectId, request, cancellationToken);
        if (newId is null)
            return NotFound(); // project does not exist

        var created = await taskService.GetTaskByIdAsync(projectId, newId.Value, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { projectId, id = newId.Value }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int projectId, int id, UpdateTaskRequestDto request, CancellationToken cancellationToken)
        => await taskService.UpdateTaskAsync(projectId, id, request, cancellationToken) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int projectId, int id, CancellationToken cancellationToken)
        => await taskService.DeleteTaskAsync(projectId, id, cancellationToken) ? NoContent() : NotFound();
}