using TaskManagement.Infrastructure.Contracts;
using TaskManagement.Infrastructure.Data;
using TaskManagement.Infrastructure.Entities;

namespace TaskManagement.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly TaskManagementDbContext _context;

    public UnitOfWork(
        TaskManagementDbContext context,
        IGenericRepository<Project> projects,
        IGenericRepository<TaskItem> tasks,
        IGenericRepository<User> users)
    {
        _context = context;
        Projects = projects;
        Tasks = tasks;
        Users = users;
    }

    public IGenericRepository<Project> Projects { get; }
    public IGenericRepository<TaskItem> Tasks { get; }
    public IGenericRepository<User> Users { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}