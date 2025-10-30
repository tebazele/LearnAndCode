using Microsoft.Extensions.Logging;
using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.DTOs.Responses;
using TaskFlowAPI.Entities;
using TaskFlowAPI.Repositories.Interfaces;
using TaskFlowAPI.Services.Interfaces;

namespace TaskFlowAPI.Services.Tasks;

/// <summary>
/// Week 7 scaffolding: methods throw until students implement them using repository + mapping helpers.
/// Week 9: students will refactor mapper/validator logic into dedicated classes.
/// </summary>
public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(ITaskRepository taskRepository, ILogger<TaskService> logger)
    {
        _taskRepository = taskRepository;
        _logger = logger;
    }

    /// <summary>
    /// TODO Week 7: Fetch all tasks, map to DTOs, and return as read-only list.
    /// Steps provided in assignment doc.
    /// </summary>
    public Task<List<TaskDto>> GetAll(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Week 7: Implement GetAll and return TaskDto list.");
    }

    /// <summary>
    /// TODO Week 7: Fetch a single task. Throw or return null when not found (see doc for guidance).
    /// </summary>
    public Task<TaskDto?> Get(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Week 7: Implement Get and handle not-found behavior.");
    }

    /// <summary>
    /// TODO Week 7: Validate request (temporary inline validation).
    /// Week 8 adds FluentValidation + custom exceptions.
    /// </summary>
    public Task<TaskDto> Add(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("Week 7: Implement Add to create a new task.");
    }

    // Helper methods intentionally private for Week 9 extraction into TaskMapper / TaskValidator classes.
    internal TaskDto MapToDto(TaskEntity entity)
    {
        return new TaskDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Priority = entity.Priority,
            DueDate = entity.DueDate,
            IsCompleted = entity.IsCompleted,
            CreatedAt = entity.CreatedAt,
            CompletedAt = entity.CompletedAt,
            ProjectId = entity.ProjectId,
            ProjectName = entity.Project?.Name ?? string.Empty
        };
    }

    internal TaskEntity MapToEntity(CreateTaskRequest request)
    {
        return new TaskEntity
        {
            Title = request.Title ?? string.Empty,
            Description = request.Description,
            Priority = request.Priority ?? 0,
            DueDate = request.DueDate,
            ProjectId = request.ProjectId ?? 1
        };
    }
}
