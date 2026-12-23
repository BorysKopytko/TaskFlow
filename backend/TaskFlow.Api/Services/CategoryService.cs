using TaskFlow.Api.Dtos;
using TaskFlow.Api.Repositories;

namespace TaskFlow.Api.Services
{
    public class CategoryService(ICategoryRepository categories, ILogger<CategoryService> logger) : ICategoryService
    {
        public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct)
            => (await categories.GetAllAsync(ct)).Select(c => new CategoryDto(c.Id, c.Name)).ToList();

        public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken ct)
        {
            var c = await categories.GetByIdAsync(id, ct) ?? throw new CategoryNotFoundException(id);
            return new CategoryDto(c.Id, c.Name);
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct)
        {
            var name = dto.Name.Trim();
            if (await categories.ExistsByNameAsync(name, ct))
                throw new ConflictException($"Category '{name}' already exists.");

            var category = new Category { Name = name };
            await categories.AddAsync(category, ct);
            logger.LogInformation("Category {CategoryId} created", category.Id);
            return new CategoryDto(category.Id, category.Name);
        }
    }
}
