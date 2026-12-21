using TaskManagement.Infrastructure.Entities;

namespace TaskManagement.Infrastructure.Contracts;

public interface IUnitOfWork
{
    IGenericRepository<Project> Projects { get; }
    IGenericRepository<TaskItem> Tasks { get; }
    IGenericRepository<User> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}