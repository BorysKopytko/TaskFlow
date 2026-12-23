using TaskFlow.Api.Dtos;

namespace TaskFlow.Api.Services
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct);
        Task<CategoryDto> GetByIdAsync(int id, CancellationToken ct);
        Task<CategoryDto> CreateAsync(CreateCategoryDto dto, CancellationToken ct);
    }
}
