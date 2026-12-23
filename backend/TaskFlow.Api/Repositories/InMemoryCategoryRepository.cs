namespace TaskFlow.Api.Repositories
{
    public class InMemoryCategoryRepository : ICategoryRepository
    {
        private readonly ConcurrentDictionary<int, Category> _items = new();
        private int _lastId;

        public InMemoryCategoryRepository()
        {
            foreach (var name in new[] { "Home", "Work", "Study" })      // стартові дані
            {
                var id = Interlocked.Increment(ref _lastId);
                _items[id] = new Category { Id = id, Name = name };
            }
        }

        public Task<Category?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            _items.TryGetValue(id, out var category);
            return Task.FromResult(category);
        }

        public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default)
            => Task.FromResult<IReadOnlyList<Category>>(_items.Values.OrderBy(c => c.Name).ToList());

        public Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
            => Task.FromResult(_items.Values.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)));

        public Task AddAsync(Category category, CancellationToken ct = default)
        {
            category.Id = Interlocked.Increment(ref _lastId);
            _items[category.Id] = category;
            return Task.CompletedTask;
        }
    }
}
