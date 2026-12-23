using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskManagement.DTO.Models.Project;
using TaskManagement.DTO.Models.Task;
using TaskManagement.Infrastructure.Contracts;

namespace TaskManagement.Queries.Project;

public class GetProjectDetailsQueryHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetProjectDetailsQuery, List<ProjectDetailsDto>>
{
    public async Task<List<ProjectDetailsDto>> Handle(GetProjectDetailsQuery request, CancellationToken cancellationToken)
    {
        // // VERSION 1: N+1. 1 query for projects, then 1 query PER project for its tasks
        // var projects = await unitOfWork.Projects.Query().AsNoTracking().ToListAsync(cancellationToken); // 1 query

        // var result = new List<ProjectDetailsDto>();
        // foreach (var p in projects)
        // {
        //     var tasks = await unitOfWork.Tasks.Query().AsNoTracking()          // +1 query each time!
        //         .Where(t => t.ProjectId == p.Id)
        //         .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.Priority,
        //             t.DueDate, t.ProjectId, t.AssignedToUserId, t.CreatedAt))
        //         .ToListAsync(cancellationToken);

        //     result.Add(new ProjectDetailsDto(p.Id, p.Name, p.Description, p.OwnerId, p.CreatedAt, tasks));
        // }
        // return result;
        // VERSION 2: Include. One query with a LEFT JOIN
// var projects = await unitOfWork.Projects.Query()
//     .AsNoTracking()
//     .Include(p => p.TaskItems)
//     .OrderBy(p => p.Id)
//     .ToListAsync(cancellationToken);      // SQL runs here

// // Mapping happens in memory, with no more SQL
// return projects
//     .Select(p => new ProjectDetailsDto(
//         p.Id, p.Name, p.Description, p.OwnerId, p.CreatedAt,
//         p.TaskItems
//             .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.Priority,
//                 t.DueDate, t.ProjectId, t.AssignedToUserId, t.CreatedAt))
//             .ToList()))
//     .ToList();
// VERSION 3: projection. One query, straight into the DTO, no Include needed
return await unitOfWork.Projects.Query()
    .AsNoTracking()
    .OrderBy(p => p.Id)
    .Select(p => new ProjectDetailsDto(
        p.Id, p.Name, p.Description, p.OwnerId, p.CreatedAt,
        p.TaskItems
            .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.Priority,
                t.DueDate, t.ProjectId, t.AssignedToUserId, t.CreatedAt))
            .ToList()))
    .ToListAsync(cancellationToken);
    }
}