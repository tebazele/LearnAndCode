using TaskFlowAPI.Entities;

namespace TaskFlowAPI.Repositories.Interfaces;

/// <summary>
/// Week 6 focus: implement this contract in <see cref="TaskRepository"/>.
/// Week 12: students will segregate this interface into reader/writer variations.
/// </summary>
public interface ITaskRepository
{
    Task<List<TaskEntity>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<TaskEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<TaskEntity> CreateAsync(TaskEntity entity, CancellationToken cancellationToken = default);

    Task UpdateAsync(TaskEntity entity, CancellationToken cancellationToken = default);

    Task DeleteAsync(TaskEntity entity, CancellationToken cancellationToken = default);
}
