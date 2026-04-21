using TaskManager.Application.DTOs;

namespace TaskManager.Application.Interfaces;

public interface ITaskService
{
    Task<PagedResultDto<TaskResponseDto>> GetAsync(TaskQueryDto query, CancellationToken cancellationToken);
    Task<TaskResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<TaskResponseDto> CreateAsync(CreateTaskDto dto, CancellationToken cancellationToken);
    Task<TaskResponseDto> UpdateAsync(int id, UpdateTaskDto dto, CancellationToken cancellationToken);
    Task DeleteAsync(int id, bool force, CancellationToken cancellationToken);
}
