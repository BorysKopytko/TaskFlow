using TaskFlow.Api.Dtos;

namespace TaskFlow.Api.Services
{
    public interface ITaskService
    {
        Task<PagedResult<TaskDto>> SearchAsync(TaskFilter filter, CancellationToken ct);
        Task<TaskDto> GetByIdAsync(int id, CancellationToken ct);
        Task<TaskDto> CreateAsync(CreateTaskDto dto, CancellationToken ct);
        Task UpdateAsync(int id, UpdateTaskDto dto, CancellationToken ct);
        Task SetCompletedAsync(int id, bool isCompleted, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
