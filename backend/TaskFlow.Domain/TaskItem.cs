namespace TaskFlow.Domain
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public Priority Priority { get; set; } = Priority.Medium;
        public bool IsCompleted { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
