using MediatR;

namespace TaskManagement.Command.Project;

public record DeleteProjectCommand(int Id) : IRequest<bool>;