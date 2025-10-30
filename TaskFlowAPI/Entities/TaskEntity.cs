namespace TaskFlowAPI.Entities;

/// <summary>
/// Week 5 scaffolding: this entity is intentionally anemic so students can add encapsulation.
/// Right now everything is public and there is almost no behavior.
/// By the end of Week 5 this class should expose private state, guard invariants,
/// and provide methods for domain behaviors (complete, reschedule, reprioritize, etc.).
/// </summary>
public class TaskEntity
{
    // TODO Week 5: Replace these auto-properties with properly encapsulated members.
    public int Id { get; set; }

    // TODO Week 5: Enforce non-empty titles and move validation into rich domain behavior.
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    // TODO Week 5: Replace primitive priority with value object or guarded property.
    public int Priority { get; set; }

    public DateTime? DueDate { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }

    public int ProjectId { get; set; }

    public ProjectEntity? Project { get; set; }

    // TODO Week 5: Add domain behaviors like Complete, Reopen, UpdateDetails, etc.
}
