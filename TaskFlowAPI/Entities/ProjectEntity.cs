namespace TaskFlowAPI.Entities;

/// <summary>
/// Week 5 scaffolding: students will enrich this entity with validation and helper methods.
/// </summary>
public class ProjectEntity
{
    // TODO Week 5: Protect invariants (non-empty name, optional description length, etc.).
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public ICollection<TaskEntity> Tasks { get; set; } = new List<TaskEntity>();

    // TODO Week 5: Introduce helper methods (AddTask, RemoveTask) once encapsulation is implemented.
}
