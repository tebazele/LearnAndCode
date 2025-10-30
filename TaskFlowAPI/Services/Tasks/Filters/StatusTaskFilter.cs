using TaskFlowAPI.Entities;

namespace TaskFlowAPI.Services.Tasks.Filters;

/// <summary>
/// Week 10: Filter tasks by status. Students will finish implementation.
/// </summary>
public class StatusTaskFilter : ITaskFilter
{
    private readonly bool _completed;

    public StatusTaskFilter(bool completed)
    {
        _completed = completed;
    }

    public bool IsMatch(TaskEntity task)
    {
        // TODO Week 10: Implement filter using TaskEntity state.
        throw new NotImplementedException("Week 10: Implement StatusTaskFilter.IsMatch");
    }
}
