using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using DomainTaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Application.Services;

public sealed class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResultDto<TaskResponseDto>> GetAsync(TaskQueryDto query, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _repository.SearchAsync(
            status: query.Status,
            text: NormalizeText(query.Text),
            page: query.Page,
            pageSize: query.PageSize,
            cancellationToken: cancellationToken);

        return new PagedResultDto<TaskResponseDto>
        {
            Data = items.Select(Map).ToArray(),
            Total = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<TaskResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Tarefa não encontrada.");
        }

        return Map(entity);
    }

    public async Task<TaskResponseDto> CreateAsync(CreateTaskDto dto, CancellationToken cancellationToken)
    {
        var entity = new TaskItem(dto.Title, dto.Description);
        await _repository.AddAsync(entity, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    public async Task<TaskResponseDto> UpdateAsync(int id, UpdateTaskDto dto, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Tarefa não encontrada.");
        }

        entity.Update(dto.Title, dto.Description, dto.Status);
        await _repository.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    public async Task DeleteAsync(int id, bool force, CancellationToken cancellationToken)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            throw new NotFoundException("Tarefa não encontrada.");
        }

        if (entity.Status == DomainTaskStatus.Completed)
        {
            throw new ConflictException("Tarefas concluídas não podem ser excluídas.");
        }

        await _repository.DeleteAsync(entity, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
    }

    private static string? NormalizeText(string? text)
    {
        var trimmed = text?.Trim();
        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }

    private static TaskResponseDto Map(TaskItem entity)
    {
        return new TaskResponseDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Status = entity.Status,
            CreatedAt = AsUtc(entity.CreatedAt),
            CompletedAt = entity.CompletedAt is null ? null : AsUtc(entity.CompletedAt.Value)
        };
    }

    private static DateTime AsUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}
