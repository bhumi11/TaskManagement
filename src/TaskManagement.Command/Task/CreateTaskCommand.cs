using MediatR;

namespace TaskManagement.Command.Tasks;

// Returns the new task id, or null if the project does not exist (→ 404)
public record CreateTaskCommand(
    int ProjectId, string Title, string? Description, string Priority,
    DateTime? DueDate, int? AssignedToUserId) : IRequest<int?>;