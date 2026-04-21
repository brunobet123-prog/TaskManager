using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using DomainTaskStatus = TaskManager.Domain.Enums.TaskStatus;
using TaskManager.Infrastructure.Context;

namespace TaskManager.Infrastructure.Repositories;

public sealed class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await _db.Tasks.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> SearchAsync(
        DomainTaskStatus? status,
        string? text,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        IQueryable<TaskItem> query = _db.Tasks.AsNoTracking();

        if (status is not null)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            var like = $"%{text}%";
            query = query.Where(x =>
                EF.Functions.Like(x.Title, like) ||
                (x.Description != null && EF.Functions.Like(x.Description, like)));
        }

        query = query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(TaskItem item, CancellationToken cancellationToken)
    {
        await _db.Tasks.AddAsync(item, cancellationToken);
    }

    public Task DeleteAsync(TaskItem item, CancellationToken cancellationToken)
    {
        _db.Tasks.Remove(item);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _db.SaveChangesAsync(cancellationToken);
    }
}
