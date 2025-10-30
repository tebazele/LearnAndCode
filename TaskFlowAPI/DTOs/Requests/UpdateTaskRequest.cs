namespace TaskFlowAPI.DTOs.Requests;

/// <summary>
/// Week 3: students add update endpoint and re-use this request body.
/// </summary>
public class UpdateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public bool? IsCompleted { get; set; }
    public int? ProjectId { get; set; }
}
