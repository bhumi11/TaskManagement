using MediatR;

namespace TaskManagement.Command.Project;

// Returns the id of the new project
public record CreateProjectCommand(string Name, string? Description, int OwnerId) : IRequest<int>;