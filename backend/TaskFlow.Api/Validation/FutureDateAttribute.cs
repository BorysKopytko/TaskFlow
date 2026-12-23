namespace TaskFlow.Api.Validation
{
    public class FutureDateAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
            => value is DateTime d && d <= DateTime.UtcNow
                ? new ValidationResult("Due date must be in the future.")
                : ValidationResult.Success;         // null теж валідний: дата необов'язкова
    }
}
