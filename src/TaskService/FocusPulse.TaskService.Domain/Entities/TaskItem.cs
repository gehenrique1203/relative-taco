namespace FocusPulse.TaskService.Domain.Entities;

/// <summary>
/// Represents a single task item in the to-do list.
/// This is a core entity in our domain.
/// </summary>
public class TaskItem
{
    public Guid Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Private constructor for EF Core.
    /// </summary>
    private TaskItem() {}

    /// <summary>
    /// Factory method to create a new task.
    /// </summary>
    public static TaskItem Create(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.", nameof(title));
        }

        return new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = description,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Marks the task as completed.
    /// </summary>
    public void Complete()
    {
        if (IsCompleted)
        {
            // idempotency: do nothing if already completed
            return;
        }

        IsCompleted = true;
        CompletedAt = DateTime.UtcNow;

        // In a real application, you would raise a domain event here.
        // For example: AddDomainEvent(new TaskCompletedEvent(this));
    }
}
