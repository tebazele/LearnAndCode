namespace TaskFlowAPI.DTOs.Requests;

/// <summary>
/// Incoming payload for creating tasks. Validators will be implemented in Week 8.
/// </summary>
public class CreateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public int? ProjectId { get; set; }
}
