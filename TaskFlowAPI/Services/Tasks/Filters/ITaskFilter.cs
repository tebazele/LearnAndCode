using TaskFlowAPI.Entities;

namespace TaskFlowAPI.Services.Tasks.Filters;

/// <summary>
/// Week 10 scaffolding: students will implement strategy pattern instances for filtering tasks.
/// </summary>
public interface ITaskFilter
{
    bool IsMatch(TaskEntity task);
}
