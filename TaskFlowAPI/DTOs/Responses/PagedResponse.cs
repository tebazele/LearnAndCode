namespace TaskFlowAPI.DTOs.Responses;

/// <summary>
/// Week 19 scaffolding: students will populate metadata and apply to controllers.
/// </summary>
public class PagedResponse<T>
{
    public IReadOnlyCollection<T> Items { get; set; } = Array.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
