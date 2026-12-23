using MediatR;

namespace TaskManagement.Command.Project;

// Returns false if the project does not exist (→ 404)
public record UpdateProjectCommand(
    int Id, string Name, string? Description, int CurrentUserId, bool IsAdmin) : IRequest;