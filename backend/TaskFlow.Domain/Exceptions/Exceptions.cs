namespace TaskFlow.Domain.Exceptions
{
    public abstract class DomainException(string message) : Exception(message);

    public class NotFoundException(string message) : DomainException(message);       // → 404
    public class ConflictException(string message) : DomainException(message);       // → 409
    public class BusinessRuleException(string message) : DomainException(message);   // → 400

    public class TaskNotFoundException(int taskId)
        : NotFoundException($"Task with id {taskId} was not found.")
    {
        public int TaskId { get; } = taskId;
    }

    public class CategoryNotFoundException(int categoryId)
        : NotFoundException($"Category with id {categoryId} was not found.")
    {
        public int CategoryId { get; } = categoryId;
    }
}
