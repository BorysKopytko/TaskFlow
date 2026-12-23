namespace TaskFlow.Api.Repositories
{
    public interface ITaskRepository
    {
        Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> SearchAsync(
            bool? isCompleted, int? categoryId, string? search, int page, int pageSize,
            CancellationToken ct = default);

        Task AddAsync(TaskItem task, CancellationToken ct = default);     // присвоює Id
        Task UpdateAsync(TaskItem task, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);   // false, якщо не знайдено
    }

    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default);
        Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
        Task AddAsync(Category category, CancellationToken ct = default);
    }
}
