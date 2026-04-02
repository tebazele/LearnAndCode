using Microsoft.Extensions.Logging;
using TaskFlowAPI.DTOs.Requests;
using TaskFlowAPI.DTOs.Responses;
using TaskFlowAPI.Entities;
using TaskFlowAPI.Repositories.Interfaces;
using TaskFlowAPI.Services.Interfaces;

namespace TaskFlowAPI.Services.Tasks;

/// <summary>.
/// Week 11: students will refactor mapper/validator logic into dedicated classes.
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

    public async Task<List<TaskDto>> GetAll(CancellationToken cancellationToken = default)
    {
        var entities = await _taskRepository.GetAllAsync(cancellationToken);
        var dtos = entities.Select(MapToDto).ToList();
        // var dtos = entities.Select(e => MapToDto(e)).ToList();

        return dtos;

        // var dtos = entities.Select(e => new TaskDto
        //     {
        //     Id = e.Id,
        //     Title = e.Title,
        //     Description = e.Description,
        //     Priority = e.Priority,
        //     DueDate = e.DueDate,
        //     IsCompleted = e.IsCompleted,
        //     CreatedAt = e.CreatedAt,
        //     CompletedAt = e.CompletedAt,
        //     ProjectId = e.ProjectId,
        //     ProjectName = e.Project?.Name ?? string.Empty
        // }).ToList();
    }

    public async Task<List<TaskDto>> GetFilteredTasks(int id, string filter, CancellationToken cancellationToken = default)
    {
        var entities = await _taskRepository.GetFilteredTasks(filter, cancellationToken);
        var dtos = entities.Select(MapToDto).ToList();
        // var dtos = entities.Select(e => MapToDto(e)).ToList();

        return dtos;
    }

    public async Task<TaskDto?> GetOne(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _taskRepository.GetByIdAsync(id, cancellationToken);

        if (entity == null)
        {
            _logger.LogWarning("Task {TaskId} not found", id);
            return null;
        }

        return MapToDto(entity);
    }

    public async Task<TaskDto> CreateTask(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title)) throw new ArgumentException("Title is required", nameof(request.Title));

        if (request.ProjectId <= 0)
        {
            throw new ArgumentException("Project ID must be positive!", nameof(request.ProjectId));

        }

        var entity = TaskEntity.Create(request.Title, request.ProjectId.Value);
        entity.Description = request.Description;
        entity.DueDate = request.DueDate;
        entity.Priority = request.Priority ?? 1;

        var savedEntity = await _taskRepository.CreateAsync(entity, cancellationToken);

        _logger.LogInformation("Created task {taskId}: {Title}", savedEntity.Id, savedEntity.Title);

        return MapToDto(savedEntity);
    }

    public Task<bool> UpdateTaskAsync(int id, CreateTaskRequest updatedTask, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("working on it");
    }

    public Task<int> DeleteTaskAsync(int taskId, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException("working on it.");
    }

    // CODE SMELL: Feature Envy (Clean Code Ch 17, p. 291)
    // This method accesses multiple properties of TaskEntity to create a DTO.
    // The mapping logic should be in a dedicated mapper class, not in the service.
    // Refactor by: Extract to TaskMapper class (Week 11 exercise).
    /// <summary>
    /// Maps a TaskEntity (database object) to a TaskDto (data transfer object).
    /// This is used to control what data about a task is sent back to the client.
    /// </summary>
    /// <param name="entity">The database entity to map.</param>
    /// <returns>A DTO suitable for sending to the client.</returns>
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
            // This is a null-conditional operator. If entity.Project is not null, it uses Project.Name.
            // Otherwise (??), it uses an empty string. This prevents errors if a task doesn't have a project.
            ProjectName = entity.Project?.Name ?? string.Empty
        };
    }

    // CODE SMELL: Duplicate Code (Clean Code Ch 17, p. 289)
    // This mapping pattern (property-by-property assignment) is similar to MapToDto above.
    // Both methods do data transformation and could share common logic.
    // Refactor by: Extract both to TaskMapper class to centralize mapping logic.
    /// <summary>
    /// Maps a CreateTaskRequest (DTO from the client) to a TaskEntity (database object).
    /// This is used to translate incoming data into a format that can be saved to the database.
    /// </summary>
    /// <param name="request">The request DTO from the client.</param>
    /// <returns>An entity ready to be saved to the database.</returns>
    internal TaskEntity MapToEntity(CreateTaskRequest request)
    {
        var entity = TaskEntity.Create(request.Title!, request.ProjectId ?? 0);

        entity.Description = request.Description;
        entity.Priority = request.Priority ?? 1;
        entity.DueDate = request.DueDate;

        return entity;

    }
}