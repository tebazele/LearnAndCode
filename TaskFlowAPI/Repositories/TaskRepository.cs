using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.Data;
using TaskFlowAPI.Entities;
using TaskFlowAPI.Repositories.Interfaces;

namespace TaskFlowAPI.Repositories;

/// <summary>
/// Week 6 scaffolding: this class throws until students implement it with EF Core.
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly TaskFlowDbContext _dbContext;

    public TaskRepository(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// TODO Week 6: Return all tasks ordered by priority, then due date.
    /// Hint: use <see cref="AsNoTracking"/> for read-only queries.
    /// Timebox: 15 minutes.
    /// </summary>
    public Task<List<TaskEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Week 6: Implement repository read operations.");
    }

    /// <summary>
    /// TODO Week 6: Query for a single task. Include the Project navigation property.
    /// Return <c>null</c> when not found.
    /// </summary>
    public Task<TaskEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Week 6: Implement repository read operations.");
    }

    /// <summary>
    /// TODO Week 6: Persist a new task. Save changes and return the entity with generated key.
    /// </summary>
    public Task<TaskEntity> CreateAsync(TaskEntity entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Week 6: Implement repository create operation.");
    }

    /// <summary>
    /// TODO Week 6: Update an existing task. Ensure concurrency-safe pattern.
    /// </summary>
    public Task UpdateAsync(TaskEntity entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Week 6: Implement repository update operation.");
    }

    /// <summary>
    /// TODO Week 6: Remove a task. Return without error when entity is already deleted.
    /// </summary>
    public Task DeleteAsync(TaskEntity entity, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Week 6: Implement repository delete operation.");
    }
}
