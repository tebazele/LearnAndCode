namespace TaskFlowAPI.DTOs.Responses;

/// <summary>
/// Simple projection for project listings (used when returning aggregated data).
/// </summary>
public class ProjectSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int ActiveTaskCount { get; set; }
}
