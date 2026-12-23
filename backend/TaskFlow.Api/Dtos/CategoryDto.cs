namespace TaskFlow.Api.Dtos
{
    public record CategoryDto(int Id, string Name);

    public class CreateCategoryDto
    {
        [Required, StringLength(100, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;
    }
}
