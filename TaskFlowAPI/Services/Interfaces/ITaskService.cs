using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.DTOs.Responses;

namespace TaskFlowAPI.Services.Interfaces;

/// <summary>
/// It defines the set of public operations that are available for managing tasks.

public interface ITaskService
{
    /// <summary>
    /// Defines a method for retrieving all tasks.
    /// </summary>
    /// <param name="cancellationToken">A token to allow the operation to be cancelled.</param>
    /// <returns>A Task that represents the asynchronous operation. The task result contains a list of TaskDto objects.</returns>
    Task<List<TaskDto>> GetAll(CancellationToken cancellationToken = default);

    Task<List<TaskDto>> GetFilteredTasks(int id, string filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Defines a method for retrieving a single task by its unique identifier.
    /// </summary>
    /// <param name="id">The ID of the task to retrieve.</param>
    /// <param name="cancellationToken">A token to allow the operation to be cancelled.</param>
    /// <returns>
    /// A Task that represents the asynchronous operation.
    /// </returns>
    Task<TaskDto?> GetOne(int id, CancellationToken cancellationToken = default); // TODO: Rename arguments too.

    /// <summary>
    /// Defines a method for creating a new task.
    /// </summary>
    /// <param name="request">The data needed to create the new task, wrapped in a CreateTaskRequest object.</param>
    /// <param name="cancellationToken">A token to allow the operation to be cancelled.</param>
    /// <returns>A Task that represents the asynchronous operation. The task result contains the newly created TaskDto.</returns>
    Task<TaskDto> CreateTask(CreateTaskRequest request, CancellationToken cancellationToken = default);

    Task<bool> UpdateTaskAsync(int id, CreateTaskRequest updatedTask, CancellationToken cancellationToken = default);

    Task<int> DeleteTaskAsync(int taskId, CancellationToken cancellationToken = default);

    // WEEK 4 TODO: Add UpdateTaskAsync and DeleteTaskAsync method signatures
    // 
    // UpdateTaskAsync:
    //   - Return type: Task<TaskDto?> (nullable because task might not exist)
    //   - Parameters: int taskId, UpdateTaskRequest request, CancellationToken cancellationToken = default
    //   - Follow the async naming convention (ends with Async)
    // 
    // DeleteTaskAsync:
    //   - Return type: Task (void async - nothing to return)
    //   - Parameters: int taskId, CancellationToken cancellationToken = default
    //   - Remember: Delete operations are idempotent (safe to call multiple times)
    //
    // Model your signatures after the existing methods above (GetAll, Get, Add).
}