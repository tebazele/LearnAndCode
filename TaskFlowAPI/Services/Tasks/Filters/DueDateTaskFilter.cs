using TaskFlowAPI.Entities;

namespace TaskFlowAPI.Services.Tasks.Filters;

/// <summary>
/// Week 10: Filter tasks by due date range.
/// </summary>
public class DueDateTaskFilter : ITaskFilter
{
    private readonly DateTime? _start;
    private readonly DateTime? _end;

    public DueDateTaskFilter(DateTime? start, DateTime? end)
    {
        _start = start;
        _end = end;
    }

    public bool IsMatch(TaskEntity task)
    {
        // TODO Week 10: Implement date range filtering.
        throw new NotImplementedException("Week 10: Implement DueDateTaskFilter.IsMatch");
    }
}
