using TaskFlowAPI.Entities;

namespace TaskFlowAPI.Services.Tasks.Filters;

/// <summary>
/// Week 10: Combine multiple filters without modifying existing ones (Open/Closed Principle).
/// </summary>
public class CompositeTaskFilter : ITaskFilter
{
    private readonly IReadOnlyCollection<ITaskFilter> _filters;

    public CompositeTaskFilter(IEnumerable<ITaskFilter> filters)
    {
        _filters = filters?.ToList() ?? new List<ITaskFilter>();
    }

    public bool IsMatch(TaskEntity task)
    {
        // TODO Week 10: Ensure all filters return true.
        throw new NotImplementedException("Week 10: Implement CompositeTaskFilter.IsMatch");
    }
}
