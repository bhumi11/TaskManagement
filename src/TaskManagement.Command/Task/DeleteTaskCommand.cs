using MediatR;

namespace TaskManagement.Command.Tasks;

public record DeleteTaskCommand(int ProjectId, int Id) : IRequest<bool>;