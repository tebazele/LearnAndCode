using TaskFlowAPI.Entities;
using TaskFlowAPI.Repositories.Interfaces;

namespace TaskFlowAPI.Tests.Unit;

/// <summary>
/// Week 13 scaffolding: In-memory fake repository.
///
/// TODO Week 13:
/// - Implement this fake so it matches the behavioral contracts in <see cref="ITaskRepository"/>.
/// - Your fake should be substitutable for the real <c>TaskRepository</c> in tests.
/// - Do NOT throw "not found" exceptions here if the interface contract says "return null".
/// </summary>
public sealed class FakeTaskRepository : ITaskRepository
{
    private readonly List<TaskEntity> _tasks = [];

    public Task<List<TaskEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // TODO Week 13: Ensure this returns an empty list when there are no tasks (not null).
        throw new NotImplementedException("Week 13: Implement FakeTaskRepository.GetAllAsync");
    }

    public Task<TaskEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // TODO Week 13: Return null when not found. Do NOT throw.
        throw new NotImplementedException("Week 13: Implement FakeTaskRepository.GetByIdAsync");
    }

    public Task<TaskEntity> CreateAsync(TaskEntity entity, CancellationToken cancellationToken = default)
    {
        // TODO Week 13: Assign a generated Id (> 0), store, and return the created entity.
        // Hint: mimic what EF would do: Id is populated after save.
        throw new NotImplementedException("Week 13: Implement FakeTaskRepository.CreateAsync");
    }

    public Task UpdateAsync(TaskEntity entity, CancellationToken cancellationToken = default)
    {
        // TODO Week 13: Update should not throw if entity doesn't exist (contract: service decides not-found behavior).
        throw new NotImplementedException("Week 13: Implement FakeTaskRepository.UpdateAsync");
    }

    public Task DeleteAsync(TaskEntity entity, CancellationToken cancellationToken = default)
    {
        // TODO Week 13: Delete should be idempotent: if entity is missing, do nothing (no throw).
        throw new NotImplementedException("Week 13: Implement FakeTaskRepository.DeleteAsync");
    }

    public Task<List<TaskEntity>> GetFilteredTasks(string filterString, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("working on it");
    }
}
