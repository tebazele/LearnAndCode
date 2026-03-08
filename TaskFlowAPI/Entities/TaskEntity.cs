// This file defines the database "Entity" for a task.
// This `TaskEntity` class represents a single task in our `Tasks` table.
// It is the most detailed and authoritative data model for a task in our system.
// Entity Framework (EF) Core uses this class to interact with the `Tasks` table in the database.

using Microsoft.AspNetCore.Components.Web;
using TaskFlowAPI.Exceptions;

namespace TaskFlowAPI.Entities;

/// <summary>
/// Represents a single task record in the database. This is a direct mapping to the `Tasks` table.
/// Week 7 scaffolding: this entity is intentionally anemic so students can add encapsulation.
/// Right now everything is public and there is almost no behavior.
/// By the end of Week 7 this class should expose private state, guard invariants,
/// and provide methods for domain behaviors (complete, reschedule, reprioritize, etc.).
/// </summary>
public class TaskEntity
{
    private TaskEntity(string title, int projectId)
    {
        if (string.IsNullOrEmpty(title))
        {
            throw new DomainValidationException("Title cannot be empty");
        }
        Title = title;
        ProjectId = projectId;
        CreatedAt = DateTime.UtcNow;
        IsCompleted = false;
        Priority = 1;
    }

    // for EF core
    private TaskEntity() { }
    public int Id { get; set; }
    // Title can only be set within the class itself (domain method below)
    public string Title { get; private set; } = string.Empty;
    // private string _title = string.Empty;
    // public required string Title
    // {
    //     get { return _title; }
    //     set
    //     {
    //         if (string.IsNullOrEmpty(value))
    //         {
    //             throw new ArgumentException("Title cannot be empty");
    //         }
    //         _title = value;
    //     }
    // }

    public string? Description { get; set; }

    private int _priority;
    public int Priority
    {
        get { return _priority; }
        set
        {
            if (value < 0 || value > 16)
            {
                throw new ArgumentException("Priority must be between 1 and 15");
            }
            _priority = value;
        }
    }

    public DateTime? DueDate { get; set; }

    public bool IsCompleted { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; private set; }

    public int ProjectId { get; set; }

    private ProjectEntity? _project;
    public ProjectEntity? Project { get; set; }

    public static TaskEntity Create(string title, int projectId)
    {
        return new TaskEntity(title, projectId);
    }

    public void Complete()
    {
        if (IsCompleted) return;

        IsCompleted = true;
        CompletedAt = DateTime.UtcNow;
    }
    // TODO Week 7: Add domain behaviors like Complete, Reopen, UpdateDetails, etc.
}