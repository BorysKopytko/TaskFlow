using TaskFlow.Api.Dtos;
using TaskFlow.Api.Mapping;
using TaskFlow.Api.Repositories;
using TaskFlow.Api.Settings;

namespace TaskFlow.Api.Services
{
    public class TaskService(
    ITaskRepository tasks,
    ICategoryRepository categories,
    IOptions<TaskSettings> options,
    ILogger<TaskService> logger) : ITaskService
    {
        private readonly TaskSettings _settings = options.Value;

        public async Task<PagedResult<TaskDto>> SearchAsync(TaskFilter filter, CancellationToken ct)
        {
            var pageSize = Math.Min(filter.PageSize ?? _settings.DefaultPageSize, _settings.MaxPageSize);

            var (items, total) = await tasks.SearchAsync(
                filter.IsCompleted, filter.CategoryId, filter.Search, filter.Page, pageSize, ct);

            return new PagedResult<TaskDto>(items.Select(t => t.ToDto()).ToList(), filter.Page, pageSize, total);
        }

        public async Task<TaskDto> GetByIdAsync(int id, CancellationToken ct)
            => (await tasks.GetByIdAsync(id, ct) ?? throw new TaskNotFoundException(id)).ToDto();

        public async Task<TaskDto> CreateAsync(CreateTaskDto dto, CancellationToken ct)
        {
            var category = await GetCategoryOrThrowAsync(dto.CategoryId, ct);

            var task = new TaskItem
            {
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim(),
                DueDate = dto.DueDate,
                Priority = dto.Priority,
                CategoryId = category.Id,
                Category = category
            };

            await tasks.AddAsync(task, ct);
            logger.LogInformation("Task {TaskId} created in category {CategoryId}", task.Id, category.Id);
            return task.ToDto();
        }

        public async Task UpdateAsync(int id, UpdateTaskDto dto, CancellationToken ct)
        {
            var task = await tasks.GetByIdAsync(id, ct) ?? throw new TaskNotFoundException(id);
            var category = await GetCategoryOrThrowAsync(dto.CategoryId, ct);

            task.Title = dto.Title.Trim();
            task.Description = dto.Description?.Trim();
            task.DueDate = dto.DueDate;
            task.Priority = dto.Priority;
            task.IsCompleted = dto.IsCompleted;
            task.CategoryId = category.Id;
            task.Category = category;

            await tasks.UpdateAsync(task, ct);
            logger.LogInformation("Task {TaskId} updated", id);
        }

        public async Task SetCompletedAsync(int id, bool isCompleted, CancellationToken ct)
        {
            var task = await tasks.GetByIdAsync(id, ct) ?? throw new TaskNotFoundException(id);
            task.IsCompleted = isCompleted;
            await tasks.UpdateAsync(task, ct);
            logger.LogInformation("Task {TaskId} marked as completed={IsCompleted}", id, isCompleted);
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            if (!await tasks.DeleteAsync(id, ct))
                throw new TaskNotFoundException(id);
            logger.LogInformation("Task {TaskId} deleted", id);
        }

        // Невалідна категорія в body це проблема запиту, а не URL, тому 400, а не 404
        private async Task<Category> GetCategoryOrThrowAsync(int categoryId, CancellationToken ct)
            => await categories.GetByIdAsync(categoryId, ct)
               ?? throw new BusinessRuleException($"Category {categoryId} does not exist.");
    }
}
