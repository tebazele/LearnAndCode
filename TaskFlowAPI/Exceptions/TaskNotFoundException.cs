namespace TaskFlowAPI.Exceptions;

/// <summary>
/// Week 8: thrown when a task is not found. Provides consistent error handling for the API.
/// </summary>
public class TaskNotFoundException : Exception
{
    public TaskNotFoundException(int taskId)
        : base($"Task with id {taskId} was not found.")
    {
        TaskId = taskId;
    }

    public int TaskId { get; }
}
