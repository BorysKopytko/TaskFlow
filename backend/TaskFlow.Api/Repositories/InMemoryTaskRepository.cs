namespace TaskFlow.Api.Repositories
{
    public class InMemoryTaskRepository : ITaskRepository
    {
        private readonly ConcurrentDictionary<int, TaskItem> _items = new();
        private int _lastId;

        public Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _items.TryGetValue(id, out var task);
            return Task.FromResult(task);
        }

        public Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> SearchAsync(
            bool? isCompleted, int? categoryId, string? search, int page, int pageSize,
            CancellationToken ct = default)
        {
            var query = _items.Values.AsEnumerable();                 // відкладене виконання

            if (isCompleted is not null) query = query.Where(t => t.IsCompleted == isCompleted);
            if (categoryId is not null) query = query.Where(t => t.CategoryId == categoryId);
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(t =>
                    t.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (t.Description?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));

            var total = query.Count();                                // перше виконання запиту

            var items = query                                         // друге виконання (з EF це були б 2 SQL-запити)
                .OrderBy(t => t.IsCompleted)
                .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
                .ThenBy(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Task.FromResult<(IReadOnlyList<TaskItem>, int)>((items, total));
        }

        public Task AddAsync(TaskItem task, CancellationToken ct = default)
        {
            task.Id = Interlocked.Increment(ref _lastId);
            _items[task.Id] = task;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(TaskItem task, CancellationToken ct = default)
        {
            _items[task.Id] = task;
            return Task.CompletedTask;
        }

        public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
            => Task.FromResult(_items.TryRemove(id, out _));
    }
}
