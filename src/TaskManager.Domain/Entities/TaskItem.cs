using TaskManager.Domain.Exceptions;
using DomainTaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Domain.Entities;

public class TaskItem
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DomainTaskStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private TaskItem() { }

    public TaskItem(string title, string? description)
    {
        SetTitle(title);
        Description = description;
        Status = DomainTaskStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        CompletedAt = null;
    }

    public void Update(string title, string? description, DomainTaskStatus status)
    {
        SetTitle(title);
        SetStatus(status);
        Description = description;
    }

    private void SetTitle(string title)
    {
        var normalized = title?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new DomainException("Título é obrigatório.");
        }

        Title = normalized;
    }

    private void SetStatus(DomainTaskStatus status)
    {
        if (Status != DomainTaskStatus.Completed && status == DomainTaskStatus.Completed)
        {
            CompletedAt = DateTime.UtcNow;
        }
        else if (Status == DomainTaskStatus.Completed && status != DomainTaskStatus.Completed)
        {
            CompletedAt = null;
        }

        Status = status;
    }
}
