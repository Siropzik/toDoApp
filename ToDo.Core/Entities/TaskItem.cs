namespace ToDo.Core.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? DueDate { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}