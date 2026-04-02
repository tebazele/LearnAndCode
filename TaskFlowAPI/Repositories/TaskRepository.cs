using Microsoft.EntityFrameworkCore; 
using TaskFlowAPI.Data; 
using TaskFlowAPI.Entities; 
using TaskFlowAPI.Repositories.Interfaces; 

namespace TaskFlowAPI.Repositories;

public class TaskRepository : ITaskRepository
{
    // TODO Week 14 (ISP):
    // Update this class to also implement ITaskReader and ITaskWriter.
    // Keep ITaskRepository for backwards compatibility during the migration.

    private readonly TaskFlowDbContext _dbContext;

    /// <param name="dbContext">The database context instance.</param>
    public TaskRepository(TaskFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<TaskEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tasks
            .AsNoTracking()
            .Include(t => t.Project)
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TaskEntity>> GetFilteredTasks(String filter, CancellationToken cancellationToken = default)
    {   
        return await _dbContext.Tasks
            .AsNoTracking()
            .Where(t => t.Title.Contains(filter))
            .Include(t => t.Project)
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ToListAsync(cancellationToken);
    }

    // CODE SMELL: Primitive Obsession (Clean Code Ch 17, p. 292)
    // Using int for ID instead of a type-safe TaskId value object.
    // This allows invalid values (negative, zero) and makes code less type-safe.
    // Refactor by: Create TaskId value object class (advanced refactoring).
    /// <summary>
    /// This method will contain the logic to find a single task by its ID in the database.
    /// TODO Week 8: Query for a single task. Include the Project navigation property.
    /// Return <c>null</c> when not found.
    /// </summary>
    public async Task<TaskEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
            
    }

    public async Task<TaskEntity> CreateAsync(TaskEntity entity, CancellationToken cancellationToken = default)
    {
        await _dbContext.Tasks.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task UpdateAsync(TaskEntity entity, CancellationToken cancellationToken = default)
    {
         _dbContext.Tasks.Update(entity); 
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(TaskEntity entity, CancellationToken cancellationToken = default)
    {
        // don't do more work than necessary
        var expectedTask = await _dbContext.Tasks
            .FirstOrDefaultAsync(t => t.Id == entity.Id, cancellationToken);

        if (expectedTask is null) return;

        _dbContext.Tasks.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}