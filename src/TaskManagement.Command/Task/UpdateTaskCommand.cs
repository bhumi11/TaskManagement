using MediatR;

namespace TaskManagement.Command.Tasks;

public record UpdateTaskCommand(
    int ProjectId, int Id, string Title, string? Description, string Status,
    string Priority, DateTime? DueDate, int? AssignedToUserId) : IRequest<bool>;