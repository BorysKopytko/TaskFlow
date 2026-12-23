using TaskFlow.Api.Validation;

namespace TaskFlow.Api.Dtos
{
    public record TaskDto(
    int Id, string Title, string? Description, DateTime? DueDate,
    Priority Priority, bool IsCompleted, int CategoryId, string CategoryName);

    public class CreateTaskDto
    {
        [Required, StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [FutureDate]
        public DateTime? DueDate { get; set; }

        [EnumDataType(typeof(Priority))]
        public Priority Priority { get; set; } = Priority.Medium;

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }

    // PUT = повна заміна. Без [FutureDate], інакше не відредагуєш назву вже простроченої задачі
    public class UpdateTaskDto
    {
        [Required, StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        [EnumDataType(typeof(Priority))]
        public Priority Priority { get; set; } = Priority.Medium;

        public bool IsCompleted { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }

    public class PatchTaskDto
    {
        [Required]                                  // bool? + Required: відрізняємо «не передали» від false
        public bool? IsCompleted { get; set; }
    }

    public class TaskFilter
    {
        public bool? IsCompleted { get; set; }
        public int? CategoryId { get; set; }
        public string? Search { get; set; }

        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;

        [Range(1, int.MaxValue)]
        public int? PageSize { get; set; }          // null → значення з налаштувань
    }

    public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
    {
        public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
