using TaskFlowAPI.Entities;

namespace TaskFlowAPI.Services.Tasks.Filters;

/// <summary>
/// Week 10: Filter tasks by allowed priority values.
/// </summary>
public class PriorityTaskFilter : ITaskFilter
{
    private readonly HashSet<int> _priorities;

    public PriorityTaskFilter(IEnumerable<int> priorities)
    {
        _priorities = priorities?.ToHashSet() ?? new HashSet<int>();
    }

    public bool IsMatch(TaskEntity task)
    {
        // TODO Week 10: Implement filter logic for priority.
        throw new NotImplementedException("Week 10: Implement PriorityTaskFilter.IsMatch");
    }
}
