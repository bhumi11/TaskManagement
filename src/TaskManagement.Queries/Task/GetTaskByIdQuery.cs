using MediatR;
using TaskManagement.DTO.Models.Task;

namespace TaskManagement.Queries.Tasks;

public record GetTaskByIdQuery(int ProjectId, int Id) : IRequest<TaskDetailsDto?>;