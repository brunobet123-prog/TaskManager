using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Exceptions;
using DomainTaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.UnitTests;

public sealed class TaskServiceTests
{
    [Fact]
    public async Task Should_Not_Delete_Completed_Task_Without_Force()
    {
        var repo = new FakeTaskRepository();
        await repo.AddAsync(new TaskItem("a", null), CancellationToken.None);
        await repo.SaveChangesAsync(CancellationToken.None);

        repo.SetStatus(id: 1, DomainTaskStatus.Completed);

        var service = new TaskService(repo);

        var ex = await Assert.ThrowsAsync<ConflictException>(() =>
            service.DeleteAsync(id: 1, force: false, CancellationToken.None));

        Assert.Contains("não podem ser excluídas", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Should_Not_Delete_Completed_Task_With_Force()
    {
        var repo = new FakeTaskRepository();
        await repo.AddAsync(new TaskItem("a", null), CancellationToken.None);
        await repo.SaveChangesAsync(CancellationToken.None);

        repo.SetStatus(id: 1, DomainTaskStatus.Completed);

        var service = new TaskService(repo);
        await Assert.ThrowsAsync<ConflictException>(() =>
            service.DeleteAsync(id: 1, force: true, CancellationToken.None));
    }

    [Fact]
    public void Should_Throw_DomainException_When_Title_Is_Empty()
    {
        Assert.Throws<DomainException>(() => new TaskItem("   ", null));
    }

    private sealed class FakeTaskRepository : ITaskRepository
    {
        private readonly List<TaskItem> _items = new();
        private int _nextId = 1;

        public Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            return Task.FromResult(_items.FirstOrDefault(x => x.Id == id));
        }

        public Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> SearchAsync(
            DomainTaskStatus? status,
            string? text,
            int page,
            int pageSize,
            CancellationToken cancellationToken)
        {
            IEnumerable<TaskItem> query = _items;

            if (status is not null)
            {
                query = query.Where(x => x.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(text))
            {
                query = query.Where(x =>
                    x.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                    (x.Description != null && x.Description.Contains(text, StringComparison.OrdinalIgnoreCase)));
            }

            query = query
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id);

            var totalCount = query.Count();

            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToArray();

            return Task.FromResult(((IReadOnlyList<TaskItem>)items, totalCount));
        }

        public Task AddAsync(TaskItem item, CancellationToken cancellationToken)
        {
            var idField = typeof(TaskItem).GetField("<Id>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            idField!.SetValue(item, _nextId++);
            _items.Add(item);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(TaskItem item, CancellationToken cancellationToken)
        {
            _items.Remove(item);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public void SetStatus(int id, DomainTaskStatus status)
        {
            var item = _items.Single(x => x.Id == id);
            item.Update(item.Title, item.Description, status);
        }
    }
}
