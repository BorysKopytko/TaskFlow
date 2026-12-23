using TaskFlow.Api.Dtos;

namespace TaskFlow.Api.Mapping
{
    public static class TaskMappings
    {
        public static TaskDto ToDto(this TaskItem t) => new(
            t.Id, t.Title, t.Description, t.DueDate, t.Priority, t.IsCompleted,
            t.CategoryId, t.Category?.Name ?? string.Empty);
    }
}
