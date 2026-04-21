using TaskManager.Domain.Entities;
using DomainTaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Application.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> SearchAsync(
        DomainTaskStatus? status,
        string? text,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task AddAsync(TaskItem item, CancellationToken cancellationToken);
    Task DeleteAsync(TaskItem item, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
